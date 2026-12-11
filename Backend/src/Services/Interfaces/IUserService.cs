using DataAccess.Repository;
using DTO.Request;
using DTO.Response;

namespace Services.Interfaces;

public interface IUserService
{
    IAttractionEntryRecordRepository EntryRecords { get; }

    Guid CreateVisitor(CreateVisitorRequest request, out bool firstUser);

    Guid CreateUserAsAdmin(AdminCreateUserRequest request);

    GetUserResponse GetUserResponseById(Guid id);

    GetUserPersonalProfileResponse GetUserPersonalProfileResponseById(Guid id);

    IEnumerable<GetUserResponse> GetUsersResponse();

    UserForTokenGenerationResponse GetUserByEmailPassword(string email, string password);

    void Modify(Guid id, ModifyUserRequest request);

    void UpdatePoints(DateTime date, string strategy);

    IEnumerable<UserRankingResponse> GetPointRanking(DateTime today, string strategy);

    IEnumerable<PointRecordResponse> GetUserPointRecords(
            Guid userId,
            DateTime today,
            string strategy);
}
