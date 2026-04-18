using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DerrubaProcessos
{
    public partial class TelaCarregamento : Form
    {
        public TelaCarregamento()
        {
            InitializeComponent();

            List<Image> imagens = new List<Image>();

            imagens.Add(ImagensSistema.loading1);
            imagens.Add(ImagensSistema.loading2);
            imagens.Add(ImagensSistema.loading3);

            Random random = new Random();
            int misturador = random.Next(0, imagens.Count);

            pictureBoxAnimado.Image = imagens[misturador];
        }
    }
}
