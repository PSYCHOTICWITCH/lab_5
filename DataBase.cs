using NPOI.OpenXml4Net.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    internal class DataBase
    {
        public List<Artist> Artists { get; } = new();
        public List<Style> Styles { get; } = new();
        public List<Painting> Paintings { get; } = new();

        public bool Exists()
        {
            return Artists != null || Styles != null || Paintings != null;
        }
    }
}
