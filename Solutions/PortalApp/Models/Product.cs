using System.Dynamic;

namespace PortalApp.Models;

public class Product
{
    private string _title;
    public string Title {
            get {
                return this._title;
            }
            set{
                this._title=value;
            }  
    }


    public int Id{get;set;}  //smart field  , auto property
    public double UnitPrice{get;set;}
    public int Stock{get;set;}
}