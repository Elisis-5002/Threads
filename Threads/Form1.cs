using System.Threading; 

namespace Threads
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            //Crear hilos es necesario para ejecutar tareas en paralelo, lo que puede mejorar el rendimiento
            //de la aplicación y permitir que realice varias tareas al mismo tiempo sin bloquear la interfaz
            //de usuario.
            //Dos procesos se quedan trabajando, bloquedos, mientras elproceso principal sigue activo
            Thread hilo = new Thread(new ThreadStart(ColorRojo)); //Crear un nuevo hilo que ejecutará el metodo
            Thread hiloVerde = new Thread(new ThreadStart(ColorVerde));                                               // método ColorRojo
            hilo.Start();
            hiloVerde.Start(); 
        }
        private void ColorRojo()
        {
            int rojo = 0;
            bool aumentar = true; 

            while (true)
            {
                if (aumentar == true)
                {
                    rojo++;
                    if (rojo == 256)
                    {
                        aumentar = false;
                        rojo = 255; 
                    }
                } else
                {
                    rojo--;                     
                    if (rojo ==-1)
                    {
                        aumentar = true;
                        rojo = 0; 
                    }
                }
                pcbColor.BackColor = (Color.FromArgb(rojo, 0,0)); //Se cambia el color del pictureBox
                Thread.Sleep(10); // sirve para hacer una pausa en la ejecución del hilo durante un tiempo
                                  // determinado, en este caso 10 milisegundos, lo que permite que el cambio
                                  // de color sea visible y no demasiado rápido.
            }
        }

        private void ColorVerde()
        {
            int verde = 0;
            bool aumentar = true;

            while (true)
            {
                if (aumentar == true)
                {
                    verde++;
                    if (verde == 256)
                    {
                        aumentar = false;
                        verde = 255;
                    }
                }
                else
                {
                    verde--;
                    if (verde == -1)
                    {
                        aumentar = true;
                        verde = 0;
                    }
                }
                pcbVerde.BackColor = (Color.FromArgb(0, verde, 0)); 
                Thread.Sleep(10); 
            }
        }
    }
}
