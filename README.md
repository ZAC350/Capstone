# VR Chemistry Lab

Proyecto Capstone – Universidad Ana G. Méndez

VR Chemistry Lab es un laboratorio de química virtual en realidad virtual (VR). La aplicación VR, desarrollada en Unity, se conecta a un portal web en Apache Tomcat (JSP/Java), que a su vez guarda y consulta los datos en una base de datos MySQL.

---

## Estructura del repositorio

```
Capstone/
├── Codigo/
│   ├── apache-tomcat-11.0.25/   → Servidor web (portal y conexión a la base de datos)
│   ├── Base de Datos/           → Export de la base de datos MySQL (.sql)
│   └── VR Chemistry Lab/        → Proyecto de Unity (aplicación VR)
├── Posters/
├── Presentaciones/
├── Reportes/
├── .gitattributes
└── README.md
```

---

## Requisitos

### Hardware
- PC con Windows y un puerto USB 3.0
- Gafas Meta Quest 2
- Cable USB 3.0 para Meta Quest Link (un cable USB 2.0 no da el ancho de banda necesario)

### Software
- Unity Hub y Unity Editor (la misma versión con la que se creó el proyecto)
- Aplicación Meta Quest Link para PC
- Java JDK 17 o más reciente (requerido por Apache Tomcat 11)
- MySQL Server (y opcionalmente MySQL Workbench)

---

## Instalación y ejecución

Sigue los pasos en este orden. El servidor web y la base de datos tienen que estar corriendo antes de abrir la aplicación VR.

### 1. Importar la base de datos

El export de la base de datos está en `Codigo/Base de Datos/`.

Opción A – MySQL Workbench:
1. Abre MySQL Workbench y conéctate a tu servidor local.
2. Ve a Server → Data Import.
3. Selecciona "Import from Self-Contained File" y escoge el archivo `.sql` de la carpeta `Base de Datos`.
4. En "Default Target Schema", crea o selecciona el schema `vrchemistry`.
5. Haz clic en Start Import.

Opción B – Línea de comandos:
```bash
mysql -u <usuario> -p -e "CREATE DATABASE IF NOT EXISTS vrchemistry;"
mysql -u <usuario> -p vrchemistry < "Codigo/Base de Datos/<archivo>.sql"
```

### 2. Configurar la conexión a la base de datos

Abre el archivo `MySQLCompleteConnector.java` en esta ruta:

```
Capstone\Codigo\apache-tomcat-11.0.25\webapps\ROOT\WEB-INF\classes\ut\JAR\VRChemistry\MySQLCompleteConnector.java
```

Cambia estas líneas con los datos de tu servidor MySQL:

```java
//Database credential <jdbc:<protocol>://<hostName>/<databaseName>>
private String DB_URL = "jdbc:mysql://localhost/vrchemistry";

//Database authorized user information
private String USER = "<tu_usuario>";
private String PASS = "<tu_contraseña>";
```

- `DB_URL`: cambia `localhost` si la base de datos está en otra máquina, y `vrchemistry` si le diste otro nombre al schema.
- `USER` y `PASS`: el usuario y la contraseña de tu MySQL.

### 3. Compilar el archivo Java (javac)

Después de editar el archivo hay que compilarlo para que Tomcat use los cambios. Desde una terminal (CMD o PowerShell):

```bash
cd Capstone\Codigo\apache-tomcat-11.0.25\webapps\ROOT\WEB-INF\classes
javac ut\JAR\VRChemistry\MySQLCompleteConnector.java
```

Verifica que se haya generado o actualizado `MySQLCompleteConnector.class` en la misma carpeta. Si no compilas, el servidor seguirá usando la conexión anterior.

### 4. Iniciar el servidor Apache Tomcat

Asegúrate de que la variable de entorno `JAVA_HOME` apunte a tu JDK. Luego:

```bash
cd Capstone\Codigo\apache-tomcat-11.0.25\bin
startup.bat
```

Abre el navegador en `http://localhost:8080/` para confirmar que el portal web carga.

Para detener el servidor: `shutdown.bat` en la misma carpeta.

> Si ya tenías Tomcat corriendo cuando compilaste el archivo Java, reinícialo (`shutdown.bat` y luego `startup.bat`).

### 5. Conectar las Meta Quest 2 con Meta Link

1. Abre la aplicación Meta Quest Link en la PC.
2. Conecta las gafas a un puerto USB 3.0 de la PC con el cable USB 3.0.
3. En las gafas, acepta los permisos y activa Quest Link (Settings → Quick Settings → Quest Link).
4. Confirma que las gafas entraron al entorno de Link.

### 6. Abrir y correr el proyecto en Unity

1. Abre Unity Hub.
2. Haz clic en Add → Add project from disk y selecciona la carpeta `Codigo/VR Chemistry Lab`.
3. Abre el proyecto (la primera vez puede tardar mientras Unity importa los assets).
4. Con Meta Link activo y Tomcat corriendo, presiona Play en el editor.
5. Ponte las gafas: la aplicación VR corre a través de Meta Link.

---

## Resumen rápido

| Paso | Qué hacer | Dónde |
|------|-----------|-------|
| 1 | Importar la base de datos `vrchemistry` | `Codigo/Base de Datos/` |
| 2 | Cambiar `DB_URL`, `USER` y `PASS` | `MySQLCompleteConnector.java` |
| 3 | Compilar con `javac` | `WEB-INF\classes` |
| 4 | Correr Tomcat (`startup.bat`) | `apache-tomcat-11.0.25\bin` |
| 5 | Conectar Quest 2 con Meta Link (USB 3.0) | App Meta Quest Link |
| 6 | Abrir el proyecto y presionar Play | Unity Hub / `Codigo/VR Chemistry Lab` |

---

## Problemas comunes

- La app VR no guarda ni carga datos: verifica que Tomcat esté corriendo y que MySQL esté activo.
- Error de conexión a la base de datos: revisa `DB_URL`, `USER` y `PASS`, y confirma que compilaste con `javac` y reiniciaste Tomcat.
- `javac` no se reconoce como comando: instala el JDK y añade su carpeta `bin` al `PATH`.
- Tomcat no inicia: confirma que `JAVA_HOME` esté configurado y que el puerto 8080 no esté ocupado.
- Las gafas no conectan por Link: usa un puerto y un cable USB 3.0, y confirma que la app Meta Quest Link esté abierta.

---

## Créditos

Proyecto Capstone desarrollado para la Universidad Ana G. Méndez por:

- Diego Sanabia Ramos
- Yabiel Vázquez González
