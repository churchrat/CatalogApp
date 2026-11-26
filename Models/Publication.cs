using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogApp.Models
{
    public class Publication
    {
        private int id;
        private string title;
        private int year;

        public int Id 
        {
            get { return id; } 
            set {  id = value; }
        }
        public string Title
        {
            get { return title; }
            set {
                if (string.IsNullOrWhiteSpace(title))
                {
                    throw new ArgumentException("Заглавието не може да бъде празно.");
                }
                else
                {
                    title = value;
                }
            } 
        }
        public int Year 
        { 
            get { return year; }
            set {
                if (year < 1500 || year > DateTime.Now.Year)
                {
                    throw new ArgumentException($"Годината трябва да е между 1500 и {DateTime.Now.Year}.");
                }
                else { year = value; }
            }
        }

        public Publication(int id, string title, int year)
        {
            Id = id;
            Title = title.Trim();
            Year = year;
        }

        public virtual string Info()
        {
            return $"ID: {Id}   Title: {Title}  Year:{Year}";
        }

        public override string ToString()
        {
            return this.Info();
        }
    }
}
