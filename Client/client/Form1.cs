//Ismail Zafer Ozdemir 28946

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace client
{
    public partial class Form1 : Form
    {
        // checker used to store printing purposes
        int checker_disconnect = 0;
        int checker_duplicate = 0;

        bool terminating = false;
        bool connected = false;
        Socket clientSocket;
        string username;

        public Form1()
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);
            InitializeComponent();
        }
 
        private void button_connect_Click(object sender, EventArgs e)
        {
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            string IP = textBox_ip.Text;

            int portNum;
            if (Int32.TryParse(textBox_port.Text, out portNum))
            {
                // username got from textBox_username
                username = textBox_username.Text; 
                if (!string.IsNullOrEmpty(username))
                {
                    try
                    {
                        clientSocket.Connect(IP, portNum);
                        // Send the username to the server
                        Byte[] usernameBuffer = Encoding.Default.GetBytes(username.PadRight(64));
                        clientSocket.Send(usernameBuffer);

                        // Wait for the server's response regarding the username
                        Byte[] responseBuffer = new Byte[1024];
                        clientSocket.Receive(responseBuffer);

                        string responseMessage = Encoding.Default.GetString(responseBuffer);
                        // trim responseMessage
                        responseMessage = responseMessage.TrimEnd('\0');
                        responseMessage = responseMessage.Trim();

                        // if responseMessage is USERNAME_OK then necessary notification printed and username allowed
                        if (responseMessage.Equals("USERNAME_OK"))
                        {
                            button_connect.Enabled = false;
                            button_disconnect.Enabled = true;
                            connected = true;
                            logs2.AppendText("Connected to the server!\n");
                            button_connect_if.Enabled = true;
                            button_connect_sps.Enabled = true;
                            groupBox1.Visible = true;
                            groupBox2.Visible = true;

                            Thread receiveThread = new Thread(Receive);
                            receiveThread.Start();
                        }
                        // if responseMessage is DUPLICATE_USERNAME then necessary notification printed and username not allowed
                        else if (responseMessage.Equals("DUPLICATE_USERNAME"))
                        {

                            // Handle duplicate username
                            checker_duplicate = 1;
                            logs2.AppendText("'" + username + "' is already in use. Choose another username.\n");
                            // Disconnect from the server after the warning
                            DisconnectFromServer(); 
                        }                    
                    }
                    catch
                    {           
                        logs2.AppendText("Could not connect to the server!\n");
                    }
                }
                else
                {
                    logs2.AppendText("Enter a valid username.\n");
                }
            }
            else
            {
                logs2.AppendText("Check the port\n");
            }
        }

        private void DisconnectFromServer()
        {
            connected = false;
            // groupBox1 used to keep IF 100 channel
            groupBox1.Visible = false;
            // groupBox1 used to keep SPS 101 channel
            groupBox2.Visible = false;
            // necessary changes are being made in here
            button_connect.Enabled = true;
            button_disconnect.Enabled = false;
            textBox_if.Enabled = false;
            textBox_sps.Enabled = false;
            button_send_if.Enabled = false;
            button_send_sps.Enabled = false;
            logs1.Clear();
            logs.Clear();
            textBox_if.Clear();
            textBox_sps.Clear();
            // Inform the server about disconnection
            string disconnectMessage = "DISCONNECT";
            Byte[] buffer = Encoding.Default.GetBytes(disconnectMessage.PadRight(64));
            clientSocket.Send(buffer);
            // Close the client socket
            clientSocket.Close();
        }

        // disconnect from server button
        private void button_disconnect_Click(object sender, EventArgs e)
        {
            checker_disconnect = 1;
            DisconnectFromServer();
            logs2.Clear();
        }

        private void Receive()
        {
            while(connected)
            {
                try
                {
                    Byte[] buffer = new Byte[1024];
                    clientSocket.Receive(buffer);

                    string incomingMessage = Encoding.Default.GetString(buffer);
                    // trim the message for clearing spaces                    
                    incomingMessage = incomingMessage.TrimEnd('\0');
                    incomingMessage = incomingMessage.Trim();
                    string prefix = incomingMessage.Substring(0, 6);
                    // decoded message is being used to store original message
                    string decodedmessage = "";
                    int mylength = incomingMessage.Length;
                    //prefix used to understand message specification
                    if (prefix == "IFSENT" || prefix == "SPSSEN")
                    {
                        if (mylength >= 7)
                        {
                            decodedmessage = incomingMessage.Substring(6);
                        }
                    }
                    // if prefix equals to IFSENT , show necessary message
                    if (prefix == "IFSENT") {
                        logs1.AppendText(decodedmessage + "\n");
                        logs2.AppendText("You got message from IF 100 channel.\n");
                    }
                    // if prefix equals to SPSSEN , show necessary message
                    else if (prefix == "SPSSEN")
                    {
                        logs.AppendText(decodedmessage + "\n");
                        logs2.AppendText("You got message from SPS 101 channel.\n");
                    }
                }
                catch
                {
                    if (!terminating)
                    {
                        //server disconnects
                        if (checker_disconnect == 1)
                        {
                            logs2.AppendText("Disconnected from the server!\n");
                        }                      
                        else if (checker_disconnect == 0 && checker_duplicate == 0)
                        {
                            logs2.Clear();
                            logs2.AppendText("The server has disconnected.\n");
                            checker_disconnect = 0;
                        }
                        // if server disconnects everything closes and Enabled become false
                        button_connect.Enabled = true;
                        button_disconnect.Enabled = false;
                        textBox_if.Enabled = false;
                        textBox_sps.Enabled = false;
                        button_send_if.Enabled = false;
                        button_send_sps.Enabled = false;
                        button_connect_if.Enabled = false;
                        button_connect_sps.Enabled = false;
                        button_disconnect_if.Enabled = false;
                        button_disconnect_sps.Enabled = false;
                        // checker are used for printing purposes
                        checker_disconnect = 0;
                        checker_duplicate = 0;
                    }
                    // if connection lost channels are no more visible
                    groupBox1.Visible = false;
                    groupBox2.Visible = false;

                    clientSocket.Close();
                    // connected become false to keep track of connection status
                    connected = false;
                    // clear the chats
                    logs1.Clear();
                    logs.Clear();
                    textBox_if.Clear();
                    textBox_sps.Clear();
                }

            }
        }
 
        private void Form1_FormClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            connected = false;
            logs1.Clear();
            logs.Clear();
            textBox_if.Clear();
            textBox_sps.Clear();
            terminating = true;
            Environment.Exit(0);
        }

        //if message sent from IF 100 channel
        private void button_send_if_Click(object sender, EventArgs e)
        {
            if (textBox_if.Text != "")
            {
                // add IFMESSAGELOG to fron in order to specify message where to sent
                string message = "IFMESSAGELOG" + textBox_if.Text;
                if (message != "" && message.Length <= 64)
                {
                    Byte[] buffer = Encoding.Default.GetBytes(message);
                    clientSocket.Send(buffer);
                    logs2.AppendText("You have sent a message to IF 100 channel.\n");
                }
            }
            else {
                logs2.AppendText("Message cannot be empty!\n");           
            }
        }

        //if message sent from SPS 101 channel
        private void button_send_sps_Click(object sender, EventArgs e)
        {
            if (textBox_sps.Text != "")
            {
                // add SPSMESSAGELO to fron in order to specify message where to sent
                string message = "SPSMESSAGELO" + textBox_sps.Text;
                if (message != "" && message.Length <= 64)
                {
                    Byte[] buffer = Encoding.Default.GetBytes(message);
                    clientSocket.Send(buffer);
                    logs2.AppendText("You have sent a message to SPS 101 channel.\n");
                }
            }
            else {
                logs2.AppendText("Message cannot be empty!\n");
            }
        }

        // if subscribe IF 100 channel pressed
        private void button_connect_if_Click(object sender, EventArgs e)
        {
            string subsMessage = "SUBSCRIBEIF";
            Byte[] buffer = Encoding.Default.GetBytes(subsMessage.PadRight(64));
            clientSocket.Send(buffer);
            button_connect_if.Enabled = false;
            button_disconnect_if.Enabled = true;
            //show necessary messages both channel chat and status
            logs2.AppendText("Subscribed to IF 100 channel.\n");
            logs1.AppendText("Welcome to IF 100 Channel\n");
            textBox_if.Enabled = true;
            button_send_if.Enabled = true;
            logs1.Enabled = true;
        }

        // if subscribe SPS 101 channel pressed
        private void button_connect_sps_Click(object sender, EventArgs e)
        {
            string subsMessage = "SUBSCRIBESPS";
            Byte[] buffer = Encoding.Default.GetBytes(subsMessage.PadRight(64));
            clientSocket.Send(buffer);
            button_connect_sps.Enabled = false;
            button_disconnect_sps.Enabled = true;
            //show necessary messages both channel chat and status
            logs2.AppendText("Subscribed to SPS 101 channel.\n");
            logs.AppendText("Welcome to SPS 101 Channel\n");
            textBox_sps.Enabled = true;
            button_send_sps.Enabled = true;
            logs.Enabled = true;
        }

        // if unsubscribe IF 100 channel pressed
        private void button_disconnect_if_Click(object sender, EventArgs e)
        {
            string subsMessage = "UNSUBSCRIBEIF";
            Byte[] buffer = Encoding.Default.GetBytes(subsMessage.PadRight(64));
            clientSocket.Send(buffer);
            button_connect_if.Enabled = true;
            button_disconnect_if.Enabled = false;
            logs2.AppendText("Unsubscribed from IF 100 channel.\n");        
            textBox_if.Enabled = false;
            button_send_if.Enabled = false;
            logs1.Enabled = false;
            logs1.Clear();
            textBox_if.Clear();      
        }

        // if unsubscribe SPS 101 channel pressed
        private void button_disconnect_sps_Click(object sender, EventArgs e)
        {
            string subsMessage = "UNSUBSCRIBESPS";
            Byte[] buffer = Encoding.Default.GetBytes(subsMessage.PadRight(64));
            clientSocket.Send(buffer);
            button_connect_sps.Enabled = true;
            button_disconnect_sps.Enabled = false;
            logs2.AppendText("Unsubscribed from SPS 101 channel.\n");
            textBox_sps.Enabled = false;
            button_send_sps.Enabled = false;
            logs.Enabled = false;
            logs.Clear();
            textBox_sps.Clear();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox_if_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void logs_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
