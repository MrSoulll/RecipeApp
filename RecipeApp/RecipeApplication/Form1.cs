using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RecipeApplication
{
    public partial class Form1 : Form
    {
        List<Tarif> tarifler = new List<Tarif>(); //tüm tarifleri saklamak için.

        public Form1()
        {
            InitializeComponent();
        }
        //tarif ekleme butonu
        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void TARİFEKLEBUTON_Click(object sender, EventArgs e)
        {
            var malzemeler = new List<Malzeme>();
            // tarife ait malzemeleri tutacak geçici bir liste
            var malzemeGirdisi = txtMalzemeler.Text.Split(',');
            foreach (var m in malzemeGirdisi)
            {
                var parts = m.Split(':');
                //Split(':') → Malzeme ismi ve miktarını ayırır.
                malzemeler.Add(new Malzeme {
                Isim = parts[0].Trim(),//Trim() boşlukları temizleyecek.
                Miktar = int.Parse(parts[1])
                });
                var tarif = new Tarif
                {
                    Baslik = txtBaslik.Text,
                    Malzemeler =malzemeler
                };
                tarifler.Add(tarif);
                lstTarifler.Items.Add(tarif.Baslik);

                txtBaslik.Clear();
                txtMalzemeler.Clear();

                

            }
        }

        private void ALISVERISLİSTESİBUTON_Click(object sender, EventArgs e)
        {
            var alisverisListesi = new Dictionary<string, int>();
        //dictionary birden fazla malzeme girilirse malzemeleri toplar
        //ve miktarlarını toplar.
        foreach(var tarif in tarifler)
            {
                foreach (var malzeme in tarif.Malzemeler)
                {
                    if (alisverisListesi.ContainsKey(malzeme.Isim))
                        alisverisListesi[malzeme.Isim] += malzeme.Miktar;
                    else
                        alisverisListesi[malzeme.Isim] = malzeme.Miktar;
                }}
                //tüm malzemeleri kontrol eder, listede varsa miktarları toplar.
                //yoksa yeni malzeme eklemesi yapar.

                lstAlisverisListesi.Items.Clear();
                foreach (var item in alisverisListesi)
                {
                lstAlisverisListesi.Items.Add($"{item.Key}: {item.Value}");
                }
            //Alışveriş listesi Dictionary’deki tüm malzemeleri ListBox’a ekler.
            //Kullanıcı tüm malzemeleri ve toplam malzeme sayısını görebilir.
        }

    }
}
