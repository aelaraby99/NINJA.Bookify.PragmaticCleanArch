using NINJA.Bookify.Domain.Entities.Users;
using Reciever = NINJA.Bookify.Domain.Entities.Users.Email;
namespace NINJA.Bookify.Application.Abstractions.Email;

public interface IEmailService
{
    Task SendAsync(Reciever to,string subject,string body);
}