using System.Collections.Generic;
using System.Web.Http;

namespace WebApiService.Controllers
{
    public class TestController : ApiController
    {
        #region Resource to Consume
        //Resource (means anything which have some data is a resource)
        static List<string> Colors = new List<string>()
        {
            "Red","Blue","Green","Purple","Magenta"
        };
        #endregion

        #region GET Request
        //GET Request (SELECT opration will perform to get list of colors)
        public IEnumerable<string> Get()
        {
            return Colors;
        }

        //GET Request (SELECT operation will perform to get single color)
        public string Get(int id)   //Consider "id" as index of color
        {
            return Colors[id];
        }
        #endregion

        #region POST Request
        //POST Request (INSERT operation will perform to add color in colors list)
        public void Post([FromBody] string Color)
        {
            Colors.Add(Color);
        }
        #endregion

        #region PUT Request
        //PUT Request (Update operation will perform, which update existing color value based on id and new color value provided)
        public void Put(int Id,[FromBody] string Color)
        {
            Colors[Id] = Color;
        }
        #endregion

        #region DELETE Request
        //DELETE Request (Delete operation will perform based on color index from the list of color)
        public void Delete(int Id)
        {
            Colors.RemoveAt(Id);
        }

        //DELETE Request (Delete operation will perform based on color name from the list of color)
        public void Delete([FromBody] string Color)
        {
            Colors.Remove(Color);
        }
        #endregion
    }
}
