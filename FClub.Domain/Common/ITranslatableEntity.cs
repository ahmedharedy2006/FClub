using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Common
{
    public interface ITranslatableEntity<TTranslation>
    {
        ICollection<TTranslation> Translations { get; set; }
    }
}
