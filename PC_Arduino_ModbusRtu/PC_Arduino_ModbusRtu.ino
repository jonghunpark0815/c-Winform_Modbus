#include "DHT.h"

#include <modbus.h>
#include <modbusDevice.h>
#include <modbusRegBank.h>
#include <modbusSlave.h>

#include <SimpleTimer.h> 

#define DHTPIN 2        // Digital pin connected to the DHT sensor
#define DHTTYPE DHT11    // DHT 11
#define debug 0


modbusDevice regBank;
modbusSlave slave;
SimpleTimer TempHumi_timer1,cds_timer2;
DHT dht1(DHTPIN, DHTTYPE);

uint16_t humi1=0;
uint16_t temp1=0;
uint16_t cds=0; 


void setup() {
 // Serial.begin(9600);
  
  //***modbus RTU********************
  //Assign the modbus device ID.  
  regBank.setId(1);
  regBank.add(1);
  regBank.add(2);
  regBank.add(3);
  //Add Analog Output registers 40001-40020 to the register bank
  regBank.add(40001);  
  regBank.add(40002);
  regBank.add(40003);    
  slave._device = &regBank;  
  // Initialize the serial port for coms at 9600 baud  
  slave.setBaud(9600);
    
  regBank.set(40001,1);
  regBank.set(40002,2);
  regBank.set(40002,3);
  //***modbus RTU********************
  pinMode( 13 ,OUTPUT);

  dht1.begin();

  TempHumi_timer1.setInterval(1000);
  cds_timer2.setInterval(500);

}



void loop() {

  SensorReading();  
  action();
  slave.run(); 
  if(debug) SerialPrint_Humi_Temp(); 
}




void SensorReading()
{
  if (TempHumi_timer1.isReady()) 
    {
      temp1 = (uint16_t)(dht1.readTemperature()*100.f);
      humi1 = (uint16_t)(dht1.readHumidity()*100.f);

      regBank.set(40001,temp1); 
      regBank.set(40002,humi1);
 
      TempHumi_timer1.reset(); 
    }

    if (cds_timer2.isReady()) 
    {
      cds=random(0, 100);
      regBank.set(40003,cds );
      cds_timer2.reset(); 
    }

}
void SerialPrint_Humi_Temp()
{
  Serial.print(F("Humidity: "));
  Serial.print(humi1);
  Serial.print(F("%  Temperature: "));
  Serial.print(temp1);
  Serial.println(F("°C "));
  Serial.print(cds); 
  Serial.println(" ug/m3");
  delay(1000);

  }

  void action()
{
  if (regBank.get(1)>0) { digitalWrite(13,HIGH);} else { digitalWrite(13,LOW);}
 // test  if (regBank.get(30)>0) { digitalWrite(relay_22,HIGH);} else { digitalWrite(relay_22,LOW);}
//if (regBank.get(22)>0) { digitalWrite(relay_22,HIGH);} else { digitalWrite(relay_22,LOW);}
// if (regBank.get(23)>0) { digitalWrite(relay_23,HIGH);} else { digitalWrite(relay_23,LOW);}


}
