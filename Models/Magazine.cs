using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogApp.Models
{
    public class Magazine : Publication
    {
        private int issue;
        public int Issue
        {
            get {  return issue; }
            set {
                if (issue <= 0)
                { throw new ArgumentException("Номерът на броя трябва да е по-голям от 0."); }
                else { issue = value; }
            }
        }

        public Magazine(int id, string title, int year, int issue):base(id, title, year)
        {
            Issue = issue;
        }

        public override string Info()
        {
            return base.Info() + ", брой: " + Issue;
        }
    }
}
