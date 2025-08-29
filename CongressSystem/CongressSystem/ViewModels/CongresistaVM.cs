using CongressSystem.Models;
using X.PagedList;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongressSystem.ViewModels
{
    public class CongresistaVM
    {
        public Congresistum oCongresista { get; set; }

        public IPagedList<Congresistum> listCongresistas { get; set; }
        public List<Abreviatura> ListaAbreviaturas { get; set; } = new List<Abreviatura>();

    }
}
