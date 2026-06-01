// following https://sirwilliam.hashnode.dev/serial-communication-between-arduino-and-unity-3d
// with some modifications
// arduino code at the bottom of this file

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System;

using System.IO.Ports; 
//require project setting:
//Project Settings -> Player -> Other Settings -> Configuration ->Api Compatibility Level -> .NET Framework

public class Manager : MonoBehaviour
{

    private List<string> ports;

    public int port_id_to_connect_to;

    public Text connection_text;
    private SerialPort serial;

    // Start is called before the first frame update
    void Start()
    {

        //check port names
        string[] port_names = SerialPort.GetPortNames();
        ports = port_names.ToList();

        //print 'em
        Debug.Log("ports:");
        for(int i=0; i<ports.Count; i++)
        {
            Debug.Log(i+": "+ports[i]);
        }

        connect_to_port();
        
    }

    public void connect_to_port()
    {
        string port = ports[port_id_to_connect_to];

        try
        {
            //attempt to create port
            serial = new SerialPort(port, 9600)
            {
                Encoding = System.Text.Encoding.UTF8,
                DtrEnable = true
            };

            //open it
            serial.Open();

            //show the text
            connection_text.text = $"Connected to {port}";
            Debug.Log(connection_text.text);
        }
        catch (Exception e)
        {
            connection_text.text = e.Message;
        }
    }

    public void disconnect()
    {
        if(serial != null){
            //close the connection if it is open
            if(serial.IsOpen){
                serial.Close();
            }

            //release resources
            serial.Dispose();
            serial = null;

            if (connection_text != null){
                connection_text.text = "disconnected";
            }

            Debug.Log("disconnected");
        }
    }

    public void turn_light_on(){
        byte[] out_buffer = new byte[1];
        out_buffer[0] = (byte)'a';
        serial.Write(out_buffer, 0, 1);
        Debug.Log("send ON");
    }
    
    public void turn_light_off(){
        byte[] out_buffer = new byte[1];
        out_buffer[0] = (byte)'b';
        serial.Write(out_buffer, 0, 1);
        Debug.Log("send OFF");
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void OnDestroy()
    {
        //make sure we disconnect when the game stops
        disconnect();
    }

}


/*
* ARDUINO CODE
*/
/*
// Unity <--> Arduino test

//basing off of this tutorial
//https://sirwilliam.hashnode.dev/serial-communication-between-arduino-and-unity-3d

void setup() {
  
  Serial.begin(9600);

  //led for blinking
  pinMode(LED_BUILTIN, OUTPUT);


  //wait for serial to connect
  while(!Serial){}

  Serial.print("HELLO!");

}

void loop() {

  //any serial communication waiting for us?
  if(Serial.available() > 0){
    String incoming = Serial.readString();
    Serial.println(incoming);

    if(incoming[0] == 'a'){
      digitalWrite(LED_BUILTIN, HIGH);
    }
    if(incoming[0] == 'b'){
      digitalWrite(LED_BUILTIN, LOW);
    }
  }

  delay(10);
}

*/