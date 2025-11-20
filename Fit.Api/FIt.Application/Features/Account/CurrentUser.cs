using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIt.Application.Features.Account
{
    public record CurrentUser(Guid Id, string Email);
}
