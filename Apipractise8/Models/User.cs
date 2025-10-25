using System.Diagnostics;
using Apipractise8.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using System.Net.Http;
namespace Apipractise8.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Title {  get; set; }
        public decimal Price {  get; set; }
        public string Description {  get; set; }
        public string Category {  get; set; }
        public string Image {  get; set; }
        public  Rating Rating{get;set; }
    }
    public class Rating
    {
        public decimal Rate { get; set; }
        public int Count { get; set; }
    }


}
