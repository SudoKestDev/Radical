using Microsoft.EntityFrameworkCore;
using Radical.Models;

namespace Radical.Misc;

public class UserManager
{
    public static async Task<User?> GetActiveUser(HttpContext context, AppDBContext dbContext)
    {
        var name = context.User.Identity?.Name;
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == name);

        return user;
    }
}