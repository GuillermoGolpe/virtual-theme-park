using DTO.Request;
using DTO.Response;

namespace Services.Interfaces;

public interface IRewardService
{
    public GetRewardResponse GetRewardById(Guid id);

    public IEnumerable<GetRewardResponse> GetRewards();

    public Guid AddReward(CreateRewardRequest reward);

    public void PurchaseReward(Guid userId, Guid rewardId, DateTime currentTime);
}
