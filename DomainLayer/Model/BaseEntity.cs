using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Model
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; }

    }
}
