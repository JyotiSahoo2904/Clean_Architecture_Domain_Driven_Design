using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IMemberRepository
    {
        List<Member> GetAllMembers();
    }
}
