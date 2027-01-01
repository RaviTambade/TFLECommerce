using System.Data.Common;
using System.Diagnostics;
using System.Dynamic;
using System.Net.Http.Headers;

namespace PortalApp.Models;
public class Catalog
{ 
    public List<Product> products=new List<Product>();

    public Catalog()
    {
        this.products.Add(new Product{ Id=12, Title="Gerbera", UnitPrice=4,Stock=99  });
        this.products.Add(new Product{ Id=13, Title="Rose",UnitPrice=5,Stock=66  });
    }

    
    //Indexer

    public Product this[int index]{
        get{return products[index];}
        set{ products[index]=value;}
    }

}