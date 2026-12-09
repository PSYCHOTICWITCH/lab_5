using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    internal class Style
    {
        private int _id;
        private string _name;

        public Style(int id, string name)
        {
            _id = id;
            _name = name;
        }

        public int Id()
        {
            return _id;
        }

        public string Name()
        {
            return _name;
        }

        public override string ToString()
        {
            return $"{_id}: {_name}";
        }

    }
}
