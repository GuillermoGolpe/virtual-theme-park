using DataAccess.Repository;
using Domain;
using DTO.Request;
using DTO.Response;
using Exceptions;
using Services.Interfaces;

namespace Services;

public class RewardService(
        IRewardRepository rewardRepository,
        IUserRepository userRepository)
    : IRewardService
{
    public IRewardRepository Rewards { get; } = rewardRepository;
    public IUserRepository Users { get; } = userRepository;

    public Guid AddReward(Reward reward)
    {
        reward.Id = Rewards.Add(reward);
        Rewards.SaveChanges();
        return reward.Id;
    }

    public Guid AddReward(CreateRewardRequest reward)
    {
        MembershipLevel? requiredLevel = null;
        if(reward.RequiredLevel is not null)
        {
            if(!Enum.TryParse<MembershipLevel>(
                    reward.RequiredLevel,
                    true,
                    out var parsedRequiredLevel))
            {
                throw new InvalidRewardConditionsException($"Invalid membership level {reward.RequiredLevel}");
            }
            else
            {
                requiredLevel = parsedRequiredLevel;
            }
        }

        var newReward = new Reward(
                reward.Name,
                reward.Description,
                reward.Price,
                reward.Stock,
                requiredLevel);
        return AddReward(newReward);
    }

    public IEnumerable<GetRewardResponse> GetRewards()
    {
        return Rewards
            .All()
            .Select(r => new GetRewardResponse(
                        r.Id,
                        r.Name,
                        r.Description,
                        r.Price,
                        r.Stock,
                        r.RequiredLevel?.ToString()));
    }

    public GetRewardResponse GetRewardById(Guid id)
    {
        var reward = Rewards.Find(id);
        if(reward is null)
        {
            throw new RewardNotFoundException($"Unable to find reward with id: {id}");
        }

        return new GetRewardResponse(
                reward.Id,
                reward.Name,
                reward.Description,
                reward.Price,
                reward.Stock,
                reward.RequiredLevel?.ToString());
    }

    public void PurchaseReward(Guid userId, Guid rewardId, DateTime purchaseTime)
    {
        var user = Users.Find(userId)!;
        var reward = Rewards.Find(rewardId)!;

        AssertUserCanPurchaseReward(user, reward);

        reward.Stock--;

        user.VisitorProfile!.TotalPoints -= reward.Price;
        user.VisitorProfile!.AddPurchase(purchaseTime, reward);

        Rewards.SaveChanges();
        Users.SaveChanges();
    }

    public static void AssertUserCanPurchaseReward(User user, Reward reward)
    {
        if(reward.Stock == 0)
        {
            throw new UserCannotPurchaseRewardException("Reward has no stock available.");
        }

        var membershipLevel = user.VisitorProfile!.Membership;
        var userPoints = user.VisitorProfile!.TotalPoints;

        if(reward.RequiredLevel is not null
                && membershipLevel != reward.RequiredLevel)
        {
            throw new UserCannotPurchaseRewardException(
                    $"Reward has required membership '{reward.RequiredLevel.ToString()}' but visitor is '{membershipLevel.ToString()}'.");
        }

        if(reward.Price > userPoints)
        {
            throw new UserCannotPurchaseRewardException(
                    $"Reward costs {reward.Price} points but visitor has {userPoints} points.");
        }
    }
}
