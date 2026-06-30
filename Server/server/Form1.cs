//Ismail Zafer Ozdemir 28946

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace server
{
    public partial class Form1 : Form
    {

        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        List<Socket> clientSockets = new List<Socket>();

        bool terminating = false;
        bool listening = false;

        public Form1()
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);
            InitializeComponent();
        }

        // to keep track of connected users
        Dictionary<string, Socket> connectedClients = new Dictionary<string, Socket>();
        // to keep track of connected users to IF 100 channel
        Dictionary<string, Socket> ifconnectedClients = new Dictionary<string, Socket>();
        // to keep track of connected users to SPS 101 channel
        Dictionary<string, Socket> spsconnectedClients = new Dictionary<string, Socket>();

        // to update connected users
        private void printUser(Dictionary<string, Socket> clients)
        {
            richTextBox1.Clear();
            foreach (var client in clients.Keys)
            {
                richTextBox1.AppendText(client + "\n");
            }
        }

        // to update connected users to if 100 channel
        private void printIf(Dictionary<string, Socket> clients)
        {
            richTextBox2.Clear();
            foreach (var client in clients.Keys)
            {
                richTextBox2.AppendText(client + "\n");
            }
        }

        // to update connected users to sps 101 channel
        private void printSps(Dictionary<string, Socket> clients)
        {
            richTextBox3.Clear();
            foreach (var client in clients.Keys)
            {
                richTextBox3.AppendText(client + "\n");
            }
        }

        // to update every rich text box in one func
        private void update() {
            printUser(connectedClients);
            printIf(ifconnectedClients);
            printSps(spsconnectedClients);     
        }

        // send message to users if someone unsubscribe due to disconnection to IF 100 channel
        private void disconnect_unsub1(string username)
        {
            // send every users that is connected
            foreach (var ifConnectedClient in ifconnectedClients)
            {
                
                try
                {
                    // encoded message to IF channel
                    string decodedMessageToSend = "IFSENTUser " + username.Trim() + " unsubscribed because user disconnected from the server.\n";
                    byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                    ifConnectedClient.Value.Send(messageBytes);

                }
                catch (Exception ex)
                {
                    // Handle exceptions if necessary
                    logs.AppendText("Error sending message to '" + ifConnectedClient.Key + "': " + ex.Message + "\n");
                }
            }

        }

        // send message to users if someone unsubscribe due to disconnection to SPS 101 channel
        private void disconnect_unsub2(string username)
        {

            foreach (var spsConnectedClient in spsconnectedClients)
            {
                
                try
                {
                    // encoded message to SPS channel
                    string decodedMessageToSend = "SPSSENUser " + username.Trim() + " unsubscribed because user disconnected from the server.\n";
                    byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                    spsConnectedClient.Value.Send(messageBytes);
                }
                catch (Exception ex)
                {
                    // Handle exceptions if necessary
                    logs.AppendText("Error sending message to '" + spsConnectedClient.Key + "': " + ex.Message + "\n");
                }
            }

        }

        private void Receive(Socket thisClient, string username)
        {
            bool connected = true;
            update();
            while (connected && !terminating)
            {
                try
                {
                    
                    Byte[] buffer = new Byte[1024];
                    
                    thisClient.Receive(buffer);
                    
                    string incomingMessage = Encoding.Default.GetString(buffer);
                    // trim incoming message
                    incomingMessage = incomingMessage.TrimEnd('\0');
                    incomingMessage = incomingMessage.Trim();
                    // prefix is used to identify the action
                    string prefix = incomingMessage.Substring(0, 11);

                    string decodedmessage = "";
                    int mylength = incomingMessage.Length;
                    // if a message sent to IF100 or SPS 101 channel
                    if (prefix == "IFMESSAGELO" || prefix == "SPSMESSAGEL")
                    {
                        if(mylength >= 12){
                            // original message stored in decodedmessage
                            decodedmessage = incomingMessage.Substring(12);
                        }
                    }

                    if (incomingMessage.Equals("DISCONNECT"))
                    {
                        /*
                        */
                    }
                    // if incoming message is equal to SUBSCRIBEIF that user subscribes to if 100 channel
                    else if(incomingMessage.Equals("SUBSCRIBEIF"))
                    {                
                        logs.AppendText("'" + username.Trim() + "' has subscribed to IF 100 channel.\n");

                        foreach (var ifConnectedClient in ifconnectedClients)
                        {
                            try
                            {
                                // Customize the decoded message or modify the logic as needed
                                string decodedMessageToSend = "IFSENTUser " + username.Trim() + " subscribed to IF 100 channel.";
                                // Convert the message to bytes and send it to the ifConnectedClient
                                byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                                ifConnectedClient.Value.Send(messageBytes);
                            }
                            catch (Exception ex)
                            {
                                logs.AppendText("Error sending message to '" + ifConnectedClient.Key + "': " + ex.Message + "\n");
                            }
                        }
                        ifconnectedClients.Add(username, thisClient);
                        // update the connected lists
                        update();
                    }
                    // if incoming message is equal to SUBSCRIBESPS that user subscribes to sps 101 channel
                    else if (incomingMessage.Equals("SUBSCRIBESPS"))
                    {                        
                        logs.AppendText("'" + username.Trim() + "' has subscribed to SPS 101 channel.\n");
                        foreach (var spsConnectedClient in spsconnectedClients)
                        {
                            try
                            {
                                // Customize the decoded message or modify the logic as needed
                                string decodedMessageToSend = "SPSSENUser " + username.Trim() + " subscribed to SPS 101 channel.";
                                // Convert the message to bytes and send it to the ifConnectedClient
                                byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                                spsConnectedClient.Value.Send(messageBytes);
                            }
                            catch (Exception ex)
                            {
                                // Handle exceptions if necessary
                                logs.AppendText("Error sending message to '" + spsConnectedClient.Key + "': " + ex.Message + "\n");
                            }
                        }
                        spsconnectedClients.Add(username, thisClient);
                        // update the connected lists
                        update();
                    }
                    // if incoming message is equal to UNSUBSCRIBEIF that user unsubscribes to if 100 channel
                    else if (incomingMessage.Equals("UNSUBSCRIBEIF"))
                    {    
                        logs.AppendText("'" + username.Trim() + "' has unsubcribed from IF 100 channel.\n");
                        ifconnectedClients.Remove(username);
                        update();

                        foreach (var ifConnectedClient in ifconnectedClients)
                        {
                            try
                            {
                                // Customize the decoded message or modify the logic as needed
                                string decodedMessageToSend = "IFSENTUser " + username.Trim() + " unsubscribed from IF 100 channel.";
                                // Convert the message to bytes and send it to the ifConnectedClient
                                byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                                ifConnectedClient.Value.Send(messageBytes);
                            }
                            catch (Exception ex)
                            {
                                // Handle exceptions if necessary
                                logs.AppendText("Error sending message to '" + ifConnectedClient.Key + "': " + ex.Message + "\n");
                            }
                        }
                    }
                    // if incoming message is equal to UNSUBSCRIBESPS that user unsubscribes to sps 101 channel
                    else if (incomingMessage.Equals("UNSUBSCRIBESPS"))
                    {                      
                        logs.AppendText("'" + username.Trim() + "' has unsubscribed from SPS 101 channel.\n");
                        spsconnectedClients.Remove(username);
                        update();

                        foreach (var spsConnectedClient in spsconnectedClients)
                        {
                            try
                            {
                                // Customize the decoded message or modify the logic as needed
                                string decodedMessageToSend = "SPSSENUser " + username.Trim() + " unsubscribed from SPS 101 channel.";
                                // Convert the message to bytes and send it to the ifConnectedClient
                                byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                                spsConnectedClient.Value.Send(messageBytes);
                            }
                            catch (Exception ex)
                            {
                                // Handle exceptions if necessary
                                logs.AppendText("Error sending message to '" + spsConnectedClient.Key + "': " + ex.Message + "\n");
                            }
                        }
                    }
                    else if (prefix == "IFMESSAGELO") {
                        logs.AppendText("IF 100 channel," + username.Trim() + ": " + decodedmessage + "\n");
                        foreach (var ifConnectedClient in ifconnectedClients)
                        {                                      
                            try
                            {
                                // Customize the decoded message or modify the logic as needed
                                string decodedMessageToSend = "IFSENT" + username.Trim() + ": " + decodedmessage;                               
                                // Convert the message to bytes and send it to the ifConnectedClient
                                byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                                ifConnectedClient.Value.Send(messageBytes);
                            }
                            catch (Exception ex)
                            {
                                // Handle exceptions if necessary
                                logs.AppendText("Error sending message to '" + ifConnectedClient.Key + "': " + ex.Message + "\n");
                            }
                        }

                    }
                    else if (prefix == "SPSMESSAGEL") {
                        //logs.AppendText("'" + username.Trim() + "' sent a message to SPS 101 channel.\n");
                        logs.AppendText("SPS 101 channel," + username.Trim() + ": " + decodedmessage + "\n");
                        foreach (var spsConnectedClient in spsconnectedClients)
                        {
                            try
                            {
                                // Customize the decoded message or modify the logic as needed
                                string decodedMessageToSend = "SPSSEN" + username.Trim() + ": " + decodedmessage;
                                // Convert the message to bytes and send it to the ifConnectedClient
                                byte[] messageBytes = Encoding.Default.GetBytes(decodedMessageToSend.PadRight(64));
                                spsConnectedClient.Value.Send(messageBytes);
                            }
                            catch (Exception ex)
                            {
                                // Handle exceptions if necessary
                                logs.AppendText("Error sending message to '" + spsConnectedClient.Key + "': " + ex.Message + "\n");
                            }
                        }
                    }
                }
                catch
                {                
                    if (!terminating)
                    {
                        

                        // if a user disconnects from server and belong to IF 100 channel a message sent to everybody in channel 
                        if(ifconnectedClients.ContainsKey(username)){
                            logs.AppendText("'" + username.Trim() + "' has unsubcribed from IF 100 channel.\n");
                            ifconnectedClients.Remove(username);
                            disconnect_unsub1(username);                      
                        }
                        // if a user disconnects from server and belong to SPS 101 channel a message sent to everybody in channel 
                        if (spsconnectedClients.ContainsKey(username))
                        {
                            logs.AppendText("'" + username.Trim() + "' has unsubscribed from SPS 101 channel.\n");
                            spsconnectedClients.Remove(username);
                            disconnect_unsub2(username);
                        }
                        connectedClients.Remove(username);
                        logs.AppendText("'" + username.Trim() + "' has disconnected\n");
                    }
                    thisClient.Close();
                    connectedClients.Remove(username);
                    connected = false;
                    update();
                }
            }
        }


        private void SendErrorMessage(Socket clientSocket, string message)
        {
            Byte[] buffer = Encoding.Default.GetBytes(message.PadRight(64));
            clientSocket.Send(buffer);
        }

        private string ReceiveUsername(Socket clientSocket)
        {
            Byte[] buffer = new Byte[1024];
            clientSocket.Receive(buffer);

            string username = Encoding.Default.GetString(buffer);
            username = username.TrimEnd('\0');  // Use TrimEnd to remove null characters

            return username;
        }

        // if username does not exist, send USERNAME_OK notification
        private void SendOKMessage(Socket clientSocket)
        {
            string message = "USERNAME_OK";
            Byte[] buffer = Encoding.Default.GetBytes(message.PadRight(64));
            clientSocket.Send(buffer);
        }

        // Modify the Accept method
        private void Accept()
        {
            while (listening)
            {
                try
                {
                    Socket newClient = serverSocket.Accept();
                    string username = ReceiveUsername(newClient);

                    if (!connectedClients.ContainsKey(username))
                    {
                        connectedClients.Add(username, newClient);

                        logs.AppendText("'" +username.Trim() + "' has connected.\n");

                        // Send a response to the client indicating the username is accepted
                        SendOKMessage(newClient);

                        Thread receiveThread = new Thread(() => Receive(newClient, username));
                        receiveThread.Start();
                    }
                    else
                    {
                        // Inform the client about the unsuccessful connection due to duplicate username.
                        logs.AppendText("A client tried to connect with an username that is already connected.\n");
                        SendErrorMessage(newClient, "DUPLICATE_USERNAME");
                        newClient.Close();
                    }
                }
                catch
                {
                    if (terminating)
                    {
                        listening = false;
                    }
                    else
                    {
                        logs.AppendText("The socket stopped working.\n");
                    }
                }
            }
        }



        private void button_listen_Click(object sender, EventArgs e)
        {
            int serverPort;

            if (Int32.TryParse(textBox_port.Text, out serverPort))
            {
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, serverPort);
                serverSocket.Bind(endPoint);
                serverSocket.Listen(10);

                listening = true;
                button_listen.Enabled = false;
                
                Thread acceptThread = new Thread(Accept);
                acceptThread.Start();

                logs.AppendText("Started listening on port: " + serverPort + "\n");
            }
            else
            {
                logs.AppendText("Please check port number \n");
            }
        }


        private void Form1_FormClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            listening = false;
            terminating = true;
            Environment.Exit(0);
        }

        
    }
}
