using Domain;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public class RewardRepository(DbContext context)
    : RemoteRepository<Reward>(context), IRewardRepository
{
}
