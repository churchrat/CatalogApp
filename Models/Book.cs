using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CatalogApp.Models
{
    public class Book : Publication
    {
        private string author;
        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrWhiteSpace(author))
                { 
                    throw new ArgumentException("Авторът не може да бъде празен."); 
                }
                else { author = value; }
            }
        }

        public Book(int id, string title, int year, string author): base(id, title, year)
        {
            Author = author.Trim();
        }

        public override string Info()
        {
            return base.Info() + $" Author: {Author}";
        }
    }
}
