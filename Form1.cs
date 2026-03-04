using System.Net.Sockets;
using System.Text;

namespace ClientProgram1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void send_button_Click(object sender, EventArgs e)
        {
            sendMessage(richTextBox1);
        }

        private void Set_Click(object sender, EventArgs e)
        {
            Thread socketTask = new Thread(Connect2Server);
            socketTask.Start();
            button1.Enabled = true; //Enable disconnect button when connection is established

        }
        private void button2_Click(object sender, EventArgs e)
        {
            // Disconnect button 
            disconnectClient();
        }

        // UI handler functions
        bool UIavilable = true;
        private void clearTextboxFromSubprocess(RichTextBox textBox)
        {
            if (UIavilable) // If it is open 
            {
                Invoke(new MethodInvoker(() => //
                {
                    textBox.Text = ""; // Clear the text box
                }));
            }
        }
        private void write2TextboxFromSubprocess(RichTextBox textBox, string text)
        {
            if (UIavilable)
            {
                Invoke(new MethodInvoker(() => //Invoke because we are calling from different processes 
                {
                    if (UIavilable) textBox.Text += "\n" + text;
                }));
            }
        }
        private void enableButtonFromSubprocess(Button button)
        {
            if (UIavilable)
            {
                Invoke(new MethodInvoker(() =>
                {
                    button.Enabled = true;
                }));
            }
        }
        private void disableButtonFromSubprocess(Button button)
        {
            if (UIavilable)
            {
                Invoke(new MethodInvoker(() =>
                {
                    button.Enabled = false;
                }));
            }
        }

        //client functions
        TcpClient client = null;
        bool keepConnection = false; //BOOLEAN TO MANTAIN CONECTION 
        private void Connect2Server()
        {
            try
            {
                string ServerAdress = textBox1.Text; //Get server address from textbox
                disableButtonFromSubprocess(button1); //Disable first button 
                client = new TcpClient(ServerAdress, 10001); //Local host and same port between user and client
                if (client.Connected)
                {
                    keepConnection = true;
                    NetworkStream stream = client.GetStream(); //get tunnel 
                    int bytesRead = 0;
                    byte[] buffer = new byte[1024];
                    while (keepConnection && client.Connected)
                    {
                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead == 0) //Breaks cycle if theres no data to read, meaning the connection is closed
                        {
                            break;
                        }
                        else //Read content and write to textbox
                        {
                            string text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            write2TextboxFromSubprocess(richTextBox2, text);
                        }
                    }
                }
                else
                {
                    write2TextboxFromSubprocess(richTextBox2, "connection failed");
                }
            }
            catch (Exception ex)
            {
                write2TextboxFromSubprocess(richTextBox2, ex.ToString());
            }
            finally
            {
                if (client != null && client.Connected) //disconnect client if it is still connected, and close stream
                {
                    NetworkStream stream = client.GetStream();
                    stream.Close();
                    client.Close();
                }
                enableButtonFromSubprocess(Set); // Enable button again to try to connect again if it was disconnected
            }
        }
        private void sendMessage(RichTextBox textBox)
        {
            if (UIavilable && client != null && client.Connected)
            {
                string message = textBox.Text; //get message
                clearTextboxFromSubprocess(textBox);//clear

                NetworkStream stream = client.GetStream(); //
                byte[] bytes2send = Encoding.UTF8.GetBytes(message); //encode message to bytes
                stream.Write(bytes2send);
            }
        }
        private void disconnectClient()
        {
            keepConnection = false; //set flag to false to break cycle and disconnect client
        }


        private void form_is_closing(object sender, FormClosingEventArgs e)
        {
            UIavilable = false;
            disconnectClient(); //Disconnect client when form is closing

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            richTextBox1.Text += "\n" + checkBox1.Checked; //Here I send the state of the checkbox to the richtextbox1
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e) //Aquí le di doble clic a la pantalla general 
        {
            textBox1.Text = "127.0.0.1";
            checkBox1.Checked = true;
            comboBox1.SelectedItem = "Santi";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            richTextBox1.Text += "\n" + comboBox1.Text; //Aquí mande la selección del combobox a escribirse en el richtextbox1
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
