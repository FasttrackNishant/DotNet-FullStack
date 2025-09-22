using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CollectionLibrary
{
   public class CollectionDemo
{
    public List<string> GetNames()
   
    {
        List<string> names = new List<string>();
        names.Add("Tom");
        names.Add(null);
        names.Add("Raj");
        names.Add("Bob");
        names.Add("Vishwajeet");
        names.Add("Raja");
        return names;
    }
}
}