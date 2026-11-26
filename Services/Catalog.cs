using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CatalogApp.Models;

namespace CatalogApp.Services
{
    public class Catalog
    {
        private List<Publication> items = new List<Publication>();

        public List<Publication> Items { get { return items; } }

        public int Count { get { return items.Count; } }

        public void Add(Publication item)
        {
            if (item != null) { items.Add(item); }
            else { MessageBox.Show("Не можеш да добавяш нищо!!!"); }
        }
        public Publication FindById(int id)
        {
            return items.Where(x => x.Id == id).First();
        }
        public List<Publication> FindByTitle(string title)
        {
            return items.Where(x => x.Title.ToLower().Contains(title.ToLower())).ToList();
        }
        public void Remove(int id)
        {
            Publication item = FindById(id);
            if (item != null) { items.Remove(item); }
            { MessageBox.Show("Не можеш да removenesh нищо!!!"); }
        }
    }
}
