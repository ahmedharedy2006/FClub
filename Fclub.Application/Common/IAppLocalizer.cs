using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Common
{
    public interface IAppLocalizer
    {
        string this[string key] { get; }
    }
}
