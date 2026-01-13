using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations; // Bu satır ekrandaki isimleri düzeltir!

namespace OdevProjesi.Models
{
    public class Ogrenci
    {
        public int Id { get; set; }

        [Display(Name = "Adı Soyadı")] 
        public string AdSoyad { get; set; }

        [Display(Name = "Bölümü")] 
        public string Bolum { get; set; }

        [Display(Name = "Not Ortalaması")] 
        public decimal Puan { get; set; }  
    }
}