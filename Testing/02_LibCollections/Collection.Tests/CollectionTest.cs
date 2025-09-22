using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using CollectionLibrary;

namespace LibCollections
{
    public class CollectionTest
    {
        CollectionDemo obj = null;

        [SetUp]
        public void Start()
        {
            obj = new CollectionDemo();
        }

        [TearDown]
        public void CloseUp()
        {
            obj = null;
        }

        [Test]
        public void GetNames_Unique()
        {
            List<string> names = obj.GetNames();
            CollectionAssert.AllItemsAreUnique(names, "Names are not unique");
        }

        [Test]
        public void GetNames_Contains_Null()
        {
            List<string>names = obj.GetNames();
            CollectionAssert.AllItemsAreNotNull(names,"Collection contains null values");
        }
    }
}