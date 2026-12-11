using DataAccess.Repository;
using DataAccessTest.Entities;

using Microsoft.EntityFrameworkCore;

namespace DataAccessTest.Repository;

public class TestRepository(DbContext context)
    : RemoteRepository<TestEntity>(context)
{
}
