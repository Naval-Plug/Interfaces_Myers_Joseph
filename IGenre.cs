using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Myers_Joseph
{
    internal interface IGenre // sets IGenere interface
    {

        public string ESRB { get; set; }

        public string Genre { get; set; }

        public string Title{ get; set; }

        public string Describe();

    }
}
