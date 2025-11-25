using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fit.Application.Features.Account
{
    public record CurrentUser(Guid Id, string Email);
}
