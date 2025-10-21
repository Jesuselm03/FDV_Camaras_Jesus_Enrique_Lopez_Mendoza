#  Introducción a la programación de juegos 2D. Cámara

Para esta práctica, se presentan 10 ejercicios de experimentación con las cámaras de Cinemachine y sus diferentes opciones en Unity. Para cada uno de los ejercicios se recoge el proceso que se ha realizado así como imágenes que lo muestran y gifs con el resultado final.

## Ejercicio 1: Dos cámaras virtuales

Para este primer ejercicio, se pedía la instalación del paquete de Cinemachine en Unity y la configuración de dos cámaras virtuales con diferentes zonas de seguimiento al jugador. 

Para ello, lo primero que se hace es instalar dicho paquete desde la ventana de Package Manager de Unity, tal y como se puede ver en la imagen.

<img width="1308" height="510" alt="img1" src="https://github.com/user-attachments/assets/76206473-00d8-452b-acda-62a4143aa368" />

Una vez hecho esto, se pueden añadir cámaras de Cinemachine a la escena y configurarlas con los diferentes ajustes disponibles. En esta práctica, se añaden dos: "VCam_Cercana" y VCam_Lejana", siendo esta primera la que sigue al jugador en una zona más pequeña y la segunda la que requiere de un mayor desplazamiento por parte del jugador para que se realice el seguimiento.

Para lograr esto se han seguido los siguientes pasos:

- Por un lado, se ha añadido al tracking target de la cámara el sprite del jugador en la escena para que tenga la instrucción de seguirlo.

- Por otro lado, se han modificado los valores de la zona muerta desde el inspector, dando un menor valor a la cámara cercana (0.1) y uno mayor a la lejana (0.7).

<img width="1917" height="1078" alt="img2" src="https://github.com/user-attachments/assets/c95cbd28-6b19-4232-8268-7f8440ef1b45" />

Los resultados finales han sido los siguientes:

**Cámara cercana:**
![gif1](https://github.com/user-attachments/assets/07e29441-6793-44c7-96e5-f06ec57bf0a0)

**Cámara lejana:**
![gif2](https://github.com/user-attachments/assets/a0753c03-f9ca-421f-9679-cfb36c7eddd4)

## Ejercicio 2: Zonas de confinamiento

Para añadir zonas de confinamiento a las cámaras creadas en el ejercicio anterior, se ha añadido el componente "Camera confiner" a cada una de ellas y, en el bounding shape, se ha añadido un Gameobject vacío con un collider 2D que actúa como delimitador de las zonas estabecidas.

<img width="576" height="300" alt="img3" src="https://github.com/user-attachments/assets/15025524-9a46-4965-bbe0-16cd5188df06" />

Los resultados obtenidos han sido los siguientes:

**Cámara cercana:**
![gif3](https://github.com/user-attachments/assets/0109d665-a724-46ba-829a-24a19175ddba)

**Cámara lejana:**
![gif4](https://github.com/user-attachments/assets/a9bcc364-62ea-439e-aa34-8ad26f0d8c8c)

## Ejercicio 3: Cámara con target group

En este tercer ejercicio, se ha creado una cámara con seguimiento a grupos. Una vez hecho esto, se han añadido otros dos sprites que actúan de jugador y se han añadido al target group para que se realice el seguimiento de todos a la vez.

<img width="601" height="260" alt="img4" src="https://github.com/user-attachments/assets/a35b41fc-6645-4cbf-a41c-6308c36a0e0c" />

El resultado conseguido con los personajes en movimiento ha sido el siguiente:

![gif5](https://github.com/user-attachments/assets/38b723c1-7ec6-418a-9507-ea233624abf8)

## Ejercicio 4: Cámara con target group y distintos pesos

Aquí, se han utilizado los sprites seleccionados para la anterior tarea y tan solo se ha modificado el target group ya existente. En el apartado de peso, se ha añadido un mayor valor al jugador de la derecha, de forma que al ejecutar el juego se le dé mayor prioridad a su seguimiento por parte de la cámara.

<img width="598" height="305" alt="img5" src="https://github.com/user-attachments/assets/982574ce-126e-4e19-837e-70f404153de8" />

Así se puede ver como, en el resultado final, la cámara mantiene todos los elementos del grupo en pantalla, pero se enfoca principalmente en el que mayor peso tiene:

![gif6](https://github.com/user-attachments/assets/9fe07829-88ab-485d-a1a8-be75d4876564)

## Ejercicio 5: Implementar zoom con w/s

En esta tarea, se ha creado un script que modifique la lente de la cámara con `Lens.OrthographicSize` de la cámara. En dicho script, se añadieron diferentes variables públicas para poder modificarlas en el inspector, las cuales son la velocidad que tendrá el zoom al pulsar las teclas, el zoom mínimo que se puede realizar y el zoom máximo.

<img width="588" height="336" alt="img6" src="https://github.com/user-attachments/assets/e08c59fc-3119-4f7b-8626-9beb4782d9f4" />

Este fue el resultado logrado con estas configuraciones:

![gif7](https://github.com/user-attachments/assets/2c1c14c1-6422-4f14-84c3-9530f3dec90c)

## Ejercicio 6: Intercambiar cámaras con teclas

Para este ejercicio, se ha creado un script con dos variables que hacen referencia a las primeras cámaras creadas y se han seleccionado las teclas "1" y "2" para realizar este cambio de cámaras dentro del juego. Al ser una variable pública, esta se puede editar desde el inspector, por lo que es ahí donde se han añadido dichas cámaras a las variables.

<img width="591" height="172" alt="img7" src="https://github.com/user-attachments/assets/f30d0423-d305-408f-8e99-858ea48c0d43" />

Al intercambiarlas dentro del juego pulsando las teclas, este fue el resultado:

![gif8](https://github.com/user-attachments/assets/d7bd8ff0-5ef2-4bda-8c88-93b8df946ad7)

## Ejercicio 7: Implementar UI para cambio de cámaras

Para poder cambiar las cámaras anteriores pero con una interfaz de usuario, se ha creado un script similar al anterior que incluye variables para cada una de las cámaras y se han asignado desde el inspector.

<img width="586" height="117" alt="img8" src="https://github.com/user-attachments/assets/08186c78-c600-4eb2-ab2b-4ac474955cf8" />

Sin embargo, la programación de cada uno de los cambios se ha asignado a una función esta vez que se han denominado como "ActivarCamara", de forma que se pueda acceder a ellas desde los botones creados en el Canvas de la UI y que se ejecuten al presionarlos.

<img width="562" height="130" alt="img9" src="https://github.com/user-attachments/assets/97316062-8383-4cc2-ba1c-3a5563423e33" />

Una vez hecho esto, se ejecuta el juego y se obtiene el siguiente resultado:

![gif9](https://github.com/user-attachments/assets/9ea1630f-e7ee-477d-8bcd-385ec1c85bac)

## Ejercicios 8 y 9: Cámara rápida/lenta

En estos ejercicios se pedía algo similar: crear una zona dentro del juego que active una cámara lenta y otra rápida usando `Time.scaleTime`. Para ello, se ha creado un script que contiene dos variables: una para la velocidad que se establecerá al colisionar con cada una de las zonas y otra que define el tiempo que durara este efecto.

<img width="592" height="115" alt="img10" src="https://github.com/user-attachments/assets/8f9280c3-d3ed-4cff-ac39-46c514535de4" />

Para que se detectase la entrada del jugador a las zonas, se ha hecho referencia a una etiqueta dentro del script llamada "Player", la cual tiene también el propio GameObject con el sprite del jugador.

<img width="312" height="60" alt="img11" src="https://github.com/user-attachments/assets/6a867731-5334-4651-ab67-d7fa9e909f13" />

Finalmente, este es el resultado que se acabó logrando:

![gif10](https://github.com/user-attachments/assets/984e4e1b-5a9f-4056-8e0a-2b74d8a57046)

## Ejercicio 10: Intercambiar cámaras por prioridad

En el último ejercicio, se pedía la creación de una zona en la escena que cambiase la prioridad de las cámaras en juego al colisionar con el jugador y, por lo tanto, que las activase según el orden.

Para ello, lo primero que se ha hecho es definir una prioridad para cada una de las cámaras que se utilizaron para el ejercicio, siendo estas 10 y 11 (la de mayor número prevalece sobre la otra).

<img width="581" height="50" alt="img12" src="https://github.com/user-attachments/assets/c30ff12a-fa2c-426e-9a45-0b1a7ca97de9" />

Luego, se ha creado un script con variables que detectasen las dos cámaras. En él, se detecta cuál de las cámaras tiene mayor prioridad asociada e intercambia los valores de las mismas al entrar en contacto con la zona delimitada para ello. Se sigue usando el tag "Player" para detectar la colisión del jugador exclusivamente.

<img width="585" height="120" alt="img13" src="https://github.com/user-attachments/assets/7807babc-04cc-4a0a-8824-61aec0549fcd" />

Al realizar estos pasos y ejecutar el juego, se obtiene este resultado:

![gif11](https://github.com/user-attachments/assets/f1bdf536-e0c7-44e4-ba3b-ddf7e18e16fc)



