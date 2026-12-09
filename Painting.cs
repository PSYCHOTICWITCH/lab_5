using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    internal class Painting
    {
        private int _id;
        private string _title;
        private int _artistId;
        private int _styleId;
        private int _year;
        private int _museumPart;

        public Painting(int id, string title, int artistId, int styleId, int year, int museumPart)
        {
            _id = id;
            _title = title;
            _artistId = artistId;
            _styleId = styleId;
            if (year > 2026 || year < 0)
            {
                _year = 0;
            }
            else
            {
                _year = year;
            }
            _museumPart = museumPart;
        }

        public int Id()
        {
            return _id;
        }
        public string Title()
        {
            return _title;
        }
        public int ArtistId()
        {
            return _artistId;
        }
        public int StyleId()
        {
            return _styleId;
        }
        public int Year()
        {
            return _year;
        }
        public int MuseumPart()
        {
            return _museumPart;
        }

        public override string ToString()
        {
            
            return $"{_id}: {_title}, {_year}, ID художника - {_artistId}, ID стиля - {_styleId}, часть - {_museumPart}";
        }

    }
}
