#  Introducción a la programación de juegos 2D. Cámara

Para esta práctica, se presentan 10 ejercicios de experimentación con las cámaras de Cinemachine y sus diferentes opciones en Unity. Para cada uno de los ejercicios se recoge el proceso que se ha realizado así como imágenes que lo muestran y gifs con el resultado final.

## Ejercicio 1: Dos cámaras virtuales

Para este primer ejercicio, se pedía la instalación del paquete de Cinemachine en Unity y la configuración de dos cámaras virtuales con diferentes zonas de seguimiento al jugador. 

Para ello, lo primero que se hace es instalar dicho paquete desde la ventana de Package Manager de Unity, tal y como se puede ver en la imagen.

img1

Una vez hecho esto, se pueden añadir cámaras de Cinemachine a la escena y configurarlas con los diferentes ajustes disponibles. En esta práctica, se añaden dos: "VCam_Cercana" y VCam_Lejana", siendo esta primera la que sigue al jugador en una zona más pequeña y la segunda la que requiere de un mayor desplazamiento por parte del jugador para que se realice el seguimiento.

Para lograr esto se han seguido los siguientes pasos:

- Por un lado, se ha añadido al tracking target de la cámara el sprite del jugador en la escena para que tenga la instrucción de seguirlo.

- Por otro lado, se han modificado los valores de la zona muerta desde el inspector, dando un menor valor a la cámara cercana (0.1) y uno mayor a la lejana (0.7).

img2

Los resultados finales han sido los siguientes:

**Cámara cercana:**
gif1

**Cámara lejana:**
gif2

## Ejercicio 2: Zonas de confinamiento

Para añadir zonas de confinamiento a las cámaras creadas en el ejercicio anterior, se ha añadido el componente "Camera confiner" a cada una de ellas y, en el bounding shape, se ha añadido un Gameobject vacío con un collider 2D que actúa como delimitador de las zonas estabecidas.

img3

Los resultados obtenidos han sido los siguientes:

**Cámara cercana:**
gif3

**Cámara lejana:**
gif4

## Ejercicio 3: Cámara con target group

En este tercer ejercicio, se ha creado una cámara con seguimiento a grupos. Una vez hecho esto, se han añadido otros dos sprites que actúan de jugador y se han añadido al target group para que se realice el seguimiento de todos a la vez.

img4

El resultado conseguido con los personajes en movimiento ha sido el siguiente:

gif5

## Ejercicio 4: Cámara con target group y distintos pesos

Aquí, se han utilizado los sprites seleccionados para la anterior tarea y tan solo se ha modificado el target group ya existente. En el apartado de peso, se ha añadido un mayor valor al jugador de la derecha, de forma que al ejecutar el juego se le dé mayor prioridad a su seguimiento por parte de la cámara.

img5

Así se puede ver como, en el resultado final, la cámara mantiene todos los elementos del grupo en pantalla, pero se enfoca principalmente en el que mayor peso tiene:

gif6

## Ejercicio 5: Implementar zoom con w/s

En esta tarea, se ha creado un script que modifique la lente de la cámara con `Lens.OrthographicSize` de la cámara. En dicho script, se añadieron diferentes variables públicas para poder modificarlas en el inspector, las cuales son la velocidad que tendrá el zoom al pulsar las teclas, el zoom mínimo que se puede realizar y el zoom máximo.

img6

Este fue el resultado logrado con estas configuraciones:

gif7

## Ejercicio 6: Intercambiar cámaras con teclas

Para este ejercicio, se ha creado un script con dos variables que hacen referencia a las primeras cámaras creadas y se han seleccionado las teclas "1" y "2" para realizar este cambio de cámaras dentro del juego. Al ser una variable pública, esta se puede editar desde el inspector, por lo que es ahí donde se han añadido dichas cámaras a las variables.

img7

Al intercambiarlas dentro del juego pulsando las teclas, este fue el resultado:

gif8

## Ejercicio 7: Implementar UI para cambio de cámaras

Para poder cambiar las cámaras anteriores pero con una interfaz de usuario, se ha creado un script similar al anterior que incluye variables para cada una de las cámaras y se han asignado desde el inspector.

img8

Sin embargo, la programación de cada uno de los cambios se ha asignado a una función esta vez que se han denominado como "ActivarCamara", de forma que se pueda acceder a ellas desde los botones creados en el Canvas de la UI y que se ejecuten al presionarlos.

img9

Una vez hecho esto, se ejecuta el juego y se obtiene el siguiente resultado:

gif 9

## Ejercicios 8 y 9: Cámara rápida/lenta

En estos ejercicios se pedía algo similar: crear una zona dentro del juego que active una cámara lenta y otra rápida usando `Time.scaleTime`. Para ello, se ha creado un script que contiene dos variables: una para la velocidad que se establecerá al colisionar con cada una de las zonas y otra que define el tiempo que durara este efecto.

img10

Para que se detectase la entrada del jugador a las zonas, se ha hecho referencia a una etiqueta dentro del script llamada "Player", la cual tiene también el propio GameObject con el sprite del jugador.

img11

Finalmente, este es el resultado que se acabó logrando:

gif10

## Ejercicio 10: Intercambiar cámaras por prioridad

En el último ejercicio, se pedía la creación de una zona en la escena que cambiase la prioridad de las cámaras en juego al colisionar con el jugador y, por lo tanto, que las activase según el orden.

Para ello, lo primero que se ha hecho es definir una prioridad para cada una de las cámaras que se utilizaron para el ejercicio, siendo estas 10 y 11 (la de mayor número prevalece sobre la otra).

img12

Luego, se ha creado un script con variables que detectasen las dos cámaras. En él, se detecta cuál de las cámaras tiene mayor prioridad asociada e intercambia los valores de las mismas al entrar en contacto con la zona delimitada para ello. Se sigue usando el tag "Player" para detectar la colisión del jugador exclusivamente.

img13

Al realizar estos pasos y ejecutar el juego, se obtiene este resultado:

gif11


