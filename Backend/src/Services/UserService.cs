using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Services.Interfaces;

namespace Services;

public class UserService(
    IUserRepository userRepository,
    IAttractionEntryRecordRepository entryRecordRepository,
    IScoringService scoringService) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IScoringService _scoringService = scoringService;

    public IAttractionEntryRecordRepository EntryRecords { get; } = entryRecordRepository;

    private const int NVisitorsToRank = 10;

    public Guid AddUser(User user)
    {
        if(_userRepository.Find(u => u.Email == user.Email) is not null)
        {
            throw new DuplicateUserException($"User with email {user.Email} already exists.");
        }

        user.Id = _userRepository.Add(user);
        _userRepository.SaveChanges();
        return user.Id;
    }

    public void DeleteUser(Guid id)
    {
        var isDeleted = _userRepository.Delete(id);
        if(!isDeleted)
        {
            throw new UserNotFoundException($"Unable to delete user with id {id}");
        }

        _userRepository.SaveChanges();
    }

    public User GetUserById(Guid id)
    {
        var user = _userRepository.Find(id);
        if(user == null)
        {
            throw new UserNotFoundException($"Unable to find user with id {id}");
        }

        return user;
    }

    public GetUserResponse GetUserResponseById(Guid id)
    {
        var user = GetUserById(id);
        VisitorProfileResponse? visitorProfileResponse = null;
        if(user.IsVisitor)
        {
            _userRepository.LoadVisitorCurrentAttraction(user);
            visitorProfileResponse = new(
                user.VisitorProfile!.Id,
                user.VisitorProfile.BirthDate,
                user.VisitorProfile.Membership.ToString(),
                user.VisitorProfile.CurrentAttraction?.Id,
                user.VisitorProfile.TotalPoints);
        }

        return new GetUserResponse(
            user.Id,
            user.Nfc,
            user.Email,
            user.FirstName,
            user.LastName,
            user.IsVisitor,
            user.IsOperator,
            user.IsAdmin,
            visitorProfileResponse);
    }

    public GetUserPersonalProfileResponse GetUserPersonalProfileResponseById(Guid id)
    {
        var user = GetUserById(id);
        VisitorProfileResponse? visitorProfileResponse = null;
        if(user.IsVisitor)
        {
            _userRepository.LoadVisitorCurrentAttraction(user);
            visitorProfileResponse = new(
                user.VisitorProfile!.Id,
                user.VisitorProfile.BirthDate,
                user.VisitorProfile.Membership.ToString(),
                user.VisitorProfile.CurrentAttraction?.Id,
                user.VisitorProfile.TotalPoints);
        }

        return new GetUserPersonalProfileResponse(
            user.Id,
            user.Nfc,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Password,
            user.IsVisitor,
            user.IsOperator,
            user.IsAdmin,
            visitorProfileResponse);
    }

    public IEnumerable<GetUserResponse> GetUsersResponse()
    {
        return _userRepository.All().Select(u => GetUserResponseById(u.Id));
    }

    public UserForTokenGenerationResponse GetUserByEmailPassword(string email, string password)
    {
        var user = _userRepository.Find(u => u.Email == email);
        if(user is null || !user.CheckPassword(password))
        {
            throw new UnauthorizedException($"There is no user with given email or password");
        }

        return new UserForTokenGenerationResponse(
            user.Id,
            user.Email,
            user.IsVisitor,
            user.IsOperator,
            user.IsAdmin);
    }

    public void Modify(Guid id, ModifyUserRequest request)
    {
        var user = GetUserById(id);
        if(user.IsVisitor)
        {
            if(request.BirthDate is null)
            {
                throw new InvalidVisitorConditionsException("The birthdate of a visitor should be set");
            }

            user.VisitorProfile!.BirthDate = request.BirthDate;
        }

        user.Password = request.Password;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        _userRepository.Update(user);
        _userRepository.SaveChanges();
    }

    public void UpdatePoints(DateTime date, string strategy)
    {
        var allVisitors = _userRepository.FindAll(u => u.IsVisitor).ToList();
        var todaysRecords = EntryRecords.FindAll(r => r.DateTime.Date == date.Date);
        var userRecords = allVisitors.ToDictionary(
            user => user,
            user => todaysRecords.Where(r => r.User!.Id == user.Id));

        foreach(var (user, records) in userRecords)
        {
            if(!records.Any())
            {
                user.VisitorProfile!.DailyPoints = 0;
                continue;
            }

            if(records.All(r => r.PendingForRanking))
            {
                user.VisitorProfile!.DailyPoints = 0;
            }

            var gained = _scoringService.CalculatePoints(strategy, records);
            user.VisitorProfile!.DailyPoints += gained;
            user.VisitorProfile!.TotalPoints += (uint)gained;

            foreach(var record in records)
            {
                EntryRecords.Update(record);
            }
        }

        _userRepository.SaveChanges();
        EntryRecords.SaveChanges();
    }

    public IEnumerable<UserRankingResponse> GetPointRanking(DateTime today, string strategy)
    {
        UpdatePoints(today, strategy);
        var visitorsWithPoints = _userRepository.FindAllVisitors(u => u.VisitorProfile!.DailyPoints > 0);
        var rankedUsers = visitorsWithPoints
            .OrderByDescending(u => u.VisitorProfile!.DailyPoints)
            .Take(NVisitorsToRank);
        return rankedUsers.Select(u => new UserRankingResponse(
            u.FirstName!,
            u.LastName!,
            u.Email!,
            u.VisitorProfile!.DailyPoints));
    }

    public Guid CreateVisitor(CreateVisitorRequest request, out bool firstUser)
    {
        var visitor = new User(request.Name, request.LastName, request.Email, request.Password)
        {
            IsVisitor = true
        };
        visitor.VisitorProfile!.BirthDate = request.DateOfBirth;
        firstUser = !_userRepository.All().Any();
        if(firstUser)
        {
            visitor.IsAdmin = true;
        }

        return AddUser(visitor);
    }

    public Guid CreateUserAsAdmin(AdminCreateUserRequest request)
    {
        var user = new User(request.Name, request.LastName, request.Email, request.Password);
        if(request.IsVisitor == true)
        {
            user.IsVisitor = true;
            if(request.DateOfBirth is null)
            {
                throw new NullBirthDateException($"Visitor date of birth cannot be null");
            }

            user.VisitorProfile!.BirthDate = request.DateOfBirth;
            var membershipString = request.MembrshipType ?? "Standard";
            if(!Enum.TryParse<MembershipLevel>(membershipString, true, out var membership))
            {
                throw new InvalidVisitorConditionsException($"Invalid membership level {membershipString}");
            }

            user.VisitorProfile!.Membership = membership;
        }

        if(request.IsOperator == true)
        {
            user.IsOperator = true;
        }

        if(request.IsAdmin == true)
        {
            user.IsAdmin = true;
        }

        return AddUser(user);
    }

    public IEnumerable<PointRecordResponse> GetUserPointRecords(
            Guid userId,
            DateTime today,
            string strategy)
    {
        UpdatePoints(today, strategy);

        var incomeRecords = EntryRecords
            .FindAll(r => !r.PendingForRanking && r.User?.Id == userId)
            .Select(r => (PointRecordResponse)new PointIncomeRecordResponse(
                        r.DateTime,
                        r.PointsAdded!.Value,
                        r.Attraction!.Id,
                        r.Attraction!.Name,
                        r.Event?.Id,
                        r.Event?.Name,
                        r.StrategyUsed!));

        var user = GetUserById(userId);

        _userRepository.LoadVisitorPurchaseRecords(user);

        var expenseRecords = user.VisitorProfile!.PurchaseRecords
            .Select(r => (PointRecordResponse)new PointExpenseRecordResponse(
                        r.PurchaseTime,
                        -(int)r.PurchasedReward!.Price,
                        r.PurchasedReward.Id,
                        r.PurchasedReward.Name));

        return incomeRecords.Concat(expenseRecords).OrderBy(r => r.Time);
    }
}
