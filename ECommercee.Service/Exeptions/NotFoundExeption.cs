using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.Exeptions
{
    public abstract  class NotFoundExeption(string message) : Exception(message)
    {
    }
    public sealed class ProductNotFoundExeptions(int id ) :NotFoundExeption($"Product With Id {id} Not Found");
    public sealed class BasketNotFoundExeptions(string id) : NotFoundExeption($"Basket With Id {id} Not Found");

}
