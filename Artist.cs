using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    internal class Artist
    {
        private int _id;
        private string _name;
        private string _surname;

        public Artist(int id, string name, string surname)
        {
            _id = id;
            _name = name;
            _surname = surname;

        }
                
        public override string ToString()
        {
            return $"{_id}: {_name} {_surname}";
        }

        public int Id()
        {
            return _id ;
        }

        public string Name()
        {
            return _name ;
        }
        public string Surname()
        {
            return _surname;
        }

        public string FullName()
        {
            return $"{_surname} {_name}";
        }
    }

}
