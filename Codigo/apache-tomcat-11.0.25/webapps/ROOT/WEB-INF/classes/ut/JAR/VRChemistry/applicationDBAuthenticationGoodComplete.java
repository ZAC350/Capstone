
//This class belongs to the ut.JAR.Facebook package
package ut.JAR.VRChemistry;

//Import the java.sql package for managing the ResulSet objects
import java.sql.* ;

//Import hashing functions
import org.apache.commons.codec.*;

//Import LocalDate functions
import java.time.LocalDate;

//Import Period functions
import java.time.Period;

//Import DateTimeParseException fuctions
import java.time.format.DateTimeParseException;


/******
	This class authenticate users using userName and passwords

*/
public class applicationDBAuthenticationGoodComplete{

	//myDBConn is an MySQLConnector object for accessing to the database
	private MySQLCompleteConnector myDBConn;
	
	
	/********
		Default constructor
		It creates a new MySQLConnector object and open a connection to the database
		@parameters:
		
	*/
	public applicationDBAuthenticationGoodComplete(){
		//Create the MySQLConnector object
		myDBConn = new MySQLCompleteConnector();
		
		//Open the connection to the database
		myDBConn.doConnection();
	}
	
	
	/*******
		authenticate method
			Authentication method
			@parameters:
			@returns:
				A ResultSet containing the userName and all roles assigned to her.
	*/
	public ResultSet authenticate(String userName, String userPass){
		
		//Declare function variables
		String fields, tables, whereClause, hashingVal;
		
		//Define the table where the selection is performed
		tables="user, roleuser";
		//Define the list fields list to retrieve assigned roles to the user
		fields ="user.userId, roleuser.roleId";
		hashingVal = hashingSha256(userName + userPass);
		whereClause="user.userId = roleuser.userId and user.userId='" +userName +"' and passHash='" + hashingVal + "'";
		
		
		System.out.println("listing...");
		
		//Return the ResultSet containing all roles assigned to the user
		return myDBConn.doSelect(fields, tables, whereClause);
	}


	/*******
		menuElements method
			Authentication method
			@parameters:
			@returns:
				A ResultSet containing the userName and all roles assigned to her.
	*/
	public ResultSet menuElements(String userName){
    
    //Declare function variables
    String fields, tables, whereClause;
    
    //Define the table where the selection is performed
    tables="roleuser, role, rolewebpage, menuelement, webpage";
    
    // CORRECCIÓN: Asegúrate de que el tercer campo sea el título de la página (webpage.title)
    fields ="rolewebpage.pageUrl, menuelement.title, webpage.title";
    
    whereClause=" roleuser.roleId=role.roleId and role.roleId=rolewebpage.roleId and menuelement.menuId = webpage.menuId";
    whereClause+=" and rolewebpage.pageUrl=webpage.pageUrl";
    
    // CORRECCIÓN 1: Usar 'roleuser.userId' para evitar ambigüedad
    // CORRECCIÓN 2: Quitar el ';' final de la cadena
    whereClause+=" and roleuser.userId='"+ userName+"' and menuelement.title != 'General' order by menuelement.title DESC, webpage.title";
    
    System.out.println("listing...");
    
    //Return the ResultSet containing all roles assigned to the user
    return myDBConn.doSelect(fields, tables, whereClause);
}
	
	
	/*******
		verifyUser method
			Authentication method
			@parameters:
			@returns:
				A ResultSet containing the userName and all roles assigned to her.
	*/
	public ResultSet verifyUser(String userName, String currentPage, String previousPage){
		
		//Declare function variables
		String fields, tables, whereClause, hashingVal;
		
		//Define the table where the selection is performed
		tables="roleuser, role, rolewebpage, webpage, user, webpageprevious";
		//Define the list fields list to retrieve assigned roles to the user
		fields ="user.userId, roleuser.roleId, user.Name ";
		whereClause=" user.userId = roleuser.userId and user.userId='" +userName +"' and role.roleId=roleuser.roleId and ";
		whereClause+=" rolewebpage.roleId=role.roleId and rolewebpage.pageUrl=webpage.pageUrl and webpage.pageUrl='" +currentPage+"' and ";
		whereClause+=" webpageprevious.previouspageUrl='"+previousPage+"' and webpageprevious.currentpageUrl=webpage.pageUrl";
		
		
		System.out.println("listing...");
		
		//Return the ResultSet containing all roles assigned to the user
		return myDBConn.doSelect(fields, tables, whereClause);
		
		
	}
	
	
	/***********
		selectProfile method
			This method return a result set that contains the information of the user to print the profile
			@parameters:
				userName: user to obtain the infromation from
				
			@returns:
				A Result Set containing the profile of the username.
	*/
	public ResultSet selectProfile(String userName){
		String fields, tables, whereClause;
		
		tables = "user";
		fields = "user.profilePicture, user.Name, user.dateOfBirth, user.gender, user.emailAddress, user.street, user.town, user.state, user.country, user.school, user.degree";
		whereClause = "user.userName='" + userName + "'";
		
		System.out.println("listing...");
		
		//Return the ResultSet containing all the profile information of the user
		return myDBConn.doSelect(fields, tables, whereClause);
	}
	
	
	
	public ResultSet selectStudent(String studentId){
    String fields, tables, whereClause;
    
    tables = "studentlist";
    fields = "studentId, studentName";
    whereClause = "studentlist.studentId = '" + studentId + "'";
    
    System.out.println("listing...");
    
    return myDBConn.doSelect(fields, tables, whereClause);
	}
	
	
	/***********
		selectFriendOptions method
			This method returns a result set that contains a list of users that the user can add to the friend list
			@parameters:
				userName: User that is searching for friends to add to the friend list
				searchfriend: Filters out people by name
				gender: Filters out people by gender
				age: Filters out people by age
				town: filters out people by town
				
			@returns:
				A Result Set containing all the users the current user can add to their friend list
	*/
	public ResultSet listFriendOptions(String userName, String searchfriend, String gender, int age, String town) {
    String fields = "user.profilePicture, user.Name, user.age, user.street, user.town, user.state, user.country, user.userName";
    String tables = "user";
    StringBuilder whereClause = new StringBuilder();

    whereClause.append("user.userName NOT IN (SELECT friendlist.friend FROM friendlist WHERE friendlist.userName = '")
               .append(userName).append("') ");
    whereClause.append("AND user.userName != '").append(userName).append("' ");

    if (searchfriend != null && !searchfriend.trim().isEmpty()) {
        whereClause.append("AND user.Name LIKE '%").append(searchfriend).append("%' ");
    }

    if (gender != null && !gender.trim().isEmpty()) {
        whereClause.append("AND user.gender = '").append(gender).append("' ");
    }

    if (age > 0) {
        whereClause.append("AND user.age = ").append(age).append(" ");
    }

    if (town != null && !town.trim().isEmpty()) {
        whereClause.append("AND user.town LIKE '%").append(town).append("%' ");
    }

    System.out.println("listing...");
    System.out.println("WHERE " + whereClause.toString());

    return myDBConn.doSelect(fields, tables, whereClause.toString());
}

	
	/***********
		selectFriendOptions method
			This method returns a result set that contains a list of users that the user can add to the friend list
			@parameters:
				userName: User that is searching for friends to add to the friend list
				
			@returns:
				A Result Set containing all the users the current user can add to their friend list
	*/
	public ResultSet listFriendOptions(String userName){
		String fields, tables, whereClause;
		
		tables="user";
		fields ="user.profilePicture, user.Name, user.age, user.street, user.town, user.state, user.country, user.userName";
		whereClause = "user.userName NOT IN(SELECT friendlist.friend FROM friendlist WHERE friendlist.userName = '"+ userName +"')";
		whereClause += " and user.userName != '" + userName + "'";
		
		System.out.println("listing...");
		
		return myDBConn.doSelect(fields, tables, whereClause);
	}


	/***********
		selectUser method
			This method returns a result set that contains the user's names and usernames in the server.
			@parameters:
				userName: THe only user that wont appear in the list\
				
			@returns:
				A Result Set containing all the users in the server except the one named by the parameter
	*/
	public ResultSet selectUser(String userName){
    String fields, tables, whereClause;
    
    tables = "user";
    // CORRECCIÓN 1: Quitamos el espacio en blanco después de user.
    // CORRECCIÓN 2: Usamos userId en lugar de userName
    fields = "user.userId, user.name"; 
    
    // CORRECCIÓN 3: Filtramos por userId
    whereClause = "user.userId != '" + userName + "'";
    
    System.out.println("listing...");
    
    return myDBConn.doSelect(fields, tables, whereClause);
}
	/***********
		selectFriendOptions method
			This method returns a result set that contains a list of users that the user can add to the friend list
			@parameters:
				userName: User that is searching for friends to add to the friend list
				searchfriend: Filters out people by name
				gender: Filters out people by gender
				age: Filters out people by age
				town: filters out people by town
				
			@returns:
				A Result Set containing all the users the current user can add to their friend list
	*/
	
	public ResultSet selectUserFull(String userId){
    String fields, tables, whereClause;
    
    // Usamos los nombres reales de tus columnas
    tables = "user LEFT JOIN roleuser ON user.userId = roleuser.userId";
    fields = "user.userId, user.name, user.email, roleuser.roleId"; 
    whereClause = "user.userId = '" + userId + "'";
    
    System.out.println("listing full user data...");
    return myDBConn.doSelect(fields, tables, whereClause);
	}
	
	
	/***********
		addUser method
			This method inserts a new user in the database
			@parameters:
				userName: Saves the username of the new account
				completeName: Saves the complete name of the user of the new account
				userPass: Saves the password of the new account
				gender: Saves the gender of the new user
				dateOfBirth: Saves the birth day of the new user
				email: Saves the email of the new user
				street: Saves the street of the physical location of the new user
				town: Saves the town of the physical location of the new user
				state: Saves the state of the physical location of the new user
				country: Saves the country of the physical location of the new user
				school: Saves the school the new user studied in
				degree: Saves the degree of the new user
				
			@returns:
				boolean value: true: the insertion was ok, an error was generated
	*/
	public boolean addUser(String userName, String completeName, String userPass, String gender, String dateOfBirth, String email, String street, String town, String state, String country, String school, String degree){
		if (dateOfBirth == null || dateOfBirth.trim().isEmpty()) {
			System.out.println("Date of Birth is null or empty. Cannot proceed.");
			return false;
		}
		
		LocalDate birthday;
		try {
			birthday = LocalDate.parse(dateOfBirth); 
		} catch (DateTimeParseException e) {
			System.out.println("Invalid date format for dateOfBirth: " + dateOfBirth);
			return false;
		}
		
		LocalDate currentDate = LocalDate.now();
		int age = Period.between(birthday, currentDate).getYears();
		
		boolean res, res2;
		String table, table2, values, values2, hashingValue;
		hashingValue=hashingSha256(userName + userPass);
		table="user";
		values="'"+userName+"', '" +hashingValue+"', '"+ completeName + "', '" + gender + "', '" + dateOfBirth + "', '" + age + "', '" + street + "', '" + town + "', '" + state + "', ' " + country + "', '" + email+ "', '" + school + "', '"+ degree +"', NULL";
		res=myDBConn.doInsert(table, values);
		System.out.println("Insertion result" + res);
		
		long millis = System.currentTimeMillis();
		Date date = new Date(millis);
		table2="roleuser";
		values2="'" + userName + "', 'rol1', '" + date + "'";		
		res2=myDBConn.doInsert(table2, values2);
		System.out.println("Insertion result" + res2);
		
		return (res && res2);
	}
	
	
	/***********
		addUser method
			This method inserts a new user in the database this one has the ability to add a role when creating the account making exclusive for administrators
			@parameters:
				userName: Saves the username of the new account
				completeName: Saves the complete name of the user of the new account
				userPass: Saves the password of the new account
				gender: Saves the gender of the new user
				dateOfBirth: Saves the birth day of the new user
				email: Saves the email of the new user
				street: Saves the street of the physical location of the new user
				town: Saves the town of the physical location of the new user
				state: Saves the state of the physical location of the new user
				country: Saves the country of the physical location of the new user
				school: Saves the school the new user studied in
				degree: Saves the degree of the new user
				role: Saves the role of the new account
				
			@returns:
				boolean value: true: the insertion was ok, an error was generated
	*/
	public boolean adminAddUser(String userName, String completeName, String userPass, String email, String role){
    boolean res;
    String table, values, hashingValue;
    
    // 1. Encriptar la contraseña
    hashingValue = hashingSha256(userName + userPass);
    
    // 2. Insertar en la tabla 'user' (solo las 4 columnas que tienes)
    table = "user";
    // El orden es: userId, passHash, name, email
    values = "'" + userName + "', '" + hashingValue + "', '" + completeName + "', '" + email + "'";
    
    res = myDBConn.doInsert(table, values);
    System.out.println("User insertion result: " + res);
    
    // 3. Insertar el rol en la tabla 'roleuser'
    if(res) {
        boolean res2;
        String table2, values2;
        long millis = System.currentTimeMillis();
        Date date = new Date(millis);
        
        table2 = "roleuser";
        // El orden es: user_userId, role_roleId, dateAssign
        values2 = "'" + userName + "', '" + role + "', '" + date + "'";
        
        res2 = myDBConn.doInsert(table2, values2);
        System.out.println("Role insertion result: " + res2);
        
        return (res && res2);
    }
    
    return false;
	}
	
	public boolean studentAdd(String studentId, String studentName, String userName){
		boolean res;
		String table, values, role;
		
		table="studentlist";
		values="'"+studentId+"', '" +studentName+"', '"+userName+"'";
		res=myDBConn.doInsert(table, values);
		System.out.println("Insertion result" + res);
		
		return (res);
	}
	
	
	/***********
		addFriend method
			This method inserts a new friend to the friendlist, it adds both the user and friend in eachothers friendlists
			@parameters:
				userName: Saves the username of the account adding a friend to their friendlist
				friend: Saves the friend that will be added to the friendlist of the user
				
			@returns:
				boolean value: true: the insertion was ok, an error was generated
	*/
	public boolean addFriend(String userName, String friend){
		
		boolean res;
		String table, values;
		table = "friendlist";
		values = "'" + userName + "', '" + friend + "'";
		res=myDBConn.doInsert(table, values);
		System.out.println("Insertion result" + res);
		
		boolean res2;
		String table2, values2;
		table2 = "friendlist";
		values2 = "'" + friend + "', '" + userName + "'";
		res2=myDBConn.doInsert(table2, values2);
		System.out.println("Insertion result" + res2);
		
		return (res && res2);
	}
	
	
	/***********
		removeUser method
			This method removesa user from the database completely
			@parameters:
				userName: Saves the username of the account that will be deleted
				
			@returns:
				boolean value: true: the deletion was ok, an error was generated
	*/
	public boolean removeUser(String userName){
    boolean res1, res2;
    String table1, whereClause1;
    String table2, whereClause2;
    
    // 1. Primero borramos el rol del usuario en la tabla 'roleuser'
    table1 = "roleuser";
    whereClause1 = "roleuser.user_userId ='" + userName + "'";
    res1 = myDBConn.deleteFrom(table1, whereClause1);
    
    // 2. Luego borramos al usuario de la tabla 'user'
    table2 = "user";
    whereClause2 = "user.userId ='" + userName + "'";
    res2 = myDBConn.deleteFrom(table2, whereClause2);
    
    System.out.println("Role deletion: " + res1 + " | User deletion: " + res2);
    
    // Retornamos true solo si el usuario se borró correctamente
    return res2;
	}
	public boolean removeStudent(String studentId){
		
		boolean res;
		String table, whereClause;
		table = "studentlist";
		whereClause = "studentlist.studentId ='" + studentId + "'";
		res=myDBConn.deleteFrom(table, whereClause);
		System.out.println("Insertion result" + res);
		
		return res;
	}
	
	/***********
		removeFriend method
			This method removes the user and friend from eachothers friendlist
			@parameters:
				userName: Saves the username of the account removing a friend from their friendlist
				friend: Saves the friend that will be removed from the friendlist of the user
				
			@returns:
				boolean value: true: the deletion was ok, an error was generated
	*/
	public boolean removeFriend(String userName, String friend){
		boolean res;
		String table, whereClause;
		table = "friendlist";
		whereClause = "friendlist.userName = '" + userName + "' and friendlist.friend = '" + friend + "'";
		res=myDBConn.deleteFrom(table, whereClause);
		System.out.println("Insertion result" + res);
		
		boolean res2;
		String table2, whereClause2;
		table2 = "friendlist";
		whereClause2 = "friendlist.userName = '" + friend + "' and friendlist.friend = '" + userName + "'";
		res2=myDBConn.deleteFrom(table2, whereClause2);
		System.out.println("Insertion result" + res);
		
		return (res && res2);
	}
	
	
	/***********
		modifyUser method
			This method modifies the accounts of the given userName (it only modifies simple text variables)
			@parameters:
				userName: Saves the username of the account being modified
				value: Saves the variable that is being modified 
				newValue: Saves the new value that will be replacing the old one.
				
			@returns:
				boolean value: true: the update was ok, an error was generated
	*/
	public boolean modifyUser(String userId, String value, String newValue){
    boolean res;
    String table, values, whereClause;
    
    table = "user";
    // El parámetro 'value' será "name" o "email"
    values = "user." + value + " = '" + newValue + "'";
    
    // CORRECCIÓN: Usar userId en lugar de userName
    whereClause = "user.userId = '" + userId + "'";
    
    res = myDBConn.update(table, values, whereClause);
    System.out.println("Modification result: " + res);
    
    return res;
	}
	
	
	/***********
		modifyBirth method
			This method modifies the accounts of the given userName, but only the birth date and age
			@parameters:
				userName: Saves the username of the account being modified
				value: Saves the variable that is being modified 
				newValue: Saves the new value that will be replacing the old one.
				
			@returns:
				boolean value: true: the update was ok, an error was generated
	*/
	public boolean modifyBirth(String userName, String value, String newValue){
		if (newValue == null || newValue.trim().isEmpty()) {
			System.out.println("Date of Birth is null or empty. Cannot proceed.");
			return false;
		}
		
		LocalDate birthday;
		try {
			birthday = LocalDate.parse(newValue); 
		} catch (DateTimeParseException e) {
			System.out.println("Invalid date format for dateOfBirth: " + newValue);
			return false;
		}
		
		LocalDate currentDate = LocalDate.now();
		int age = Period.between(birthday, currentDate).getYears();
		
		boolean res;
		String table, values, whereClause;
		table = "user";
		values = "user." + value + " = '" + newValue + "', user.age = '" + age + "'";
		whereClause = "user.userName = '" + userName + "'";
		res=myDBConn.update(table, values, whereClause);
		System.out.println("Insertion result" + res);
		
		return res;
	}
	
	
	/***********
		modifyPass method
			This method modifies the accounts of the given userName, but only the password beacuase the password has to be hashed and saved 
			@parameters:
				userName: Saves the username of the account being modified
				value: Saves the variable that is being modified 
				newValue: Saves the new value that will be replacing the old one.
				
			@returns:
				boolean value: true: the update was ok, an error was generated
	*/
	public boolean modifyPass(String userName, String value, String newValue){
		boolean res;
		String table, values, whereClause, hashingValue;
		hashingValue=hashingSha256(userName + newValue);
		
		table = "user";
		values = "user." + value + " = '" + hashingValue + "'";
		whereClause = "user.userName = '" + userName + "'";
		res=myDBConn.update(table, values, whereClause);
		System.out.println("Insertion result" + res);
		
		return res;
	}
	
	/***********
		modifyRole method
			This method modifies the accounts of the given userName, but only modifies the role of the account (can only be accessed by administrators
			@parameters:
				userName: Saves the username of the account being modified
				value: Saves the variable that is being modified 
				newValue: Saves the new value that will be replacing the old one.
				
			@returns:
				boolean value: true: the update was ok, an error was generated
	*/
	public boolean modifyRole(String userId, String columnName, String newValue){
    boolean res;
    String table, values, whereClause;
    
    table = "roleuser";
    
    // Usamos el nombre de columna correcto (roleId)
    values = "roleuser." + columnName + " = '" + newValue + "'";
    
    // CORRECCIÓN: Usar roleuser.userId en lugar de roleuser.userName
    whereClause = "roleuser.userId = '" + userId + "'";
    
    res = myDBConn.update(table, values, whereClause);
    System.out.println("Role update result: " + res);
    
    return res;
	}
	
	public ResultSet selectStudentList(String userName){
    String fields, tables, whereClause;
    
    tables = "studentlist";
    fields = "studentId, studentName";
    whereClause = "userId='" + userName + "'";
    
    System.out.println("listing...");
    
    return myDBConn.doSelect(fields, tables, whereClause);
}

/***********
    selectAllStudentsForAdmin method
        This method returns ALL students in the system, joined with their teacher's name.
*/
public ResultSet selectAllStudentsForAdmin(){
    String fields, tables, whereClause;
    
    // Unimos studentlist con user para obtener el nombre del profesor
    tables = "studentlist JOIN user ON studentlist.userId = user.userId";
    
    // Traemos: ID, Nombre del estudiante, Nombre del profesor (dueño)
    fields = "studentlist.studentId, studentlist.studentName, user.name";
    
    // Sin filtro WHERE, para traer a todos
    whereClause = "1=1";
    
    System.out.println("listing all students for admin...");
    return myDBConn.doSelect(fields, tables, whereClause);
}

/***********
    selectAllTeachers method
        Returns a ResultSet with all users who have the 'rol1' role.
*/
public ResultSet selectAllTeachers(){
    String fields, tables, whereClause;
    
    tables = "user JOIN roleuser ON user.userId = roleuser.userId";
    fields = "user.userId, user.name";
    whereClause = "roleuser.roleId = 'rol1'";
    
    System.out.println("listing teachers...");
    return myDBConn.doSelect(fields, tables, whereClause);
}

/***********
    modifyStudent method
        This method updates the name of a student given their ID
        @parameters:
            studentId: The ID of the student to modify
            newStudentName: The new name for the student
        @returns:
            boolean value: true if successful
*/
public boolean modifyStudent(String studentId, String newStudentName){
    boolean res;
    String table, values, whereClause;
    
    table = "studentlist";
    // Actualizamos la columna studentName
    values = "studentName = '" + newStudentName + "'";
    // Filtramos por el ID del estudiante
    whereClause = "studentId = '" + studentId + "'";
    
    res = myDBConn.update(table, values, whereClause);
    System.out.println("Modification result: " + res);
    
    return res;
}

/***********
    selectGrades method
        This method returns the grades of a specific student
*/
public ResultSet selectGrades(String studentId){
    String fields, tables, whereClause;
    
    // Unimos las tablas para obtener el título del quiz y la nota
    tables = "quizAttempt, quiz";
    
    // Seleccionamos el título del quiz y la calificación
    fields = "quiz.title, quizAttempt.score, quizAttempt.attemptDate";
    
    // Condición: que el intento pertenezca al estudiante y que el ID del quiz coincida
    whereClause = "quizAttempt.quizId = quiz.quizId AND quizAttempt.studentId = '" + studentId + "'";
    
    System.out.println("listing grades...");
    
    return myDBConn.doSelect(fields, tables, whereClause);
}
	
	
	
	/*********
		hashingSha256 method
			Generates a hash value using the sha256 algorithm.
			@parameters: Plain text
			@returns: the hash string based on the plainText
	*/
	private String hashingSha256(String plainText){
			String sha256hex = org.apache.commons.codec.digest.DigestUtils.sha256Hex(plainText); 
			return sha256hex;
	}
	
	
	/*********
		close method
			Close the connection to the database.
			This method must be called at the end of each page/object that instatiates a applicationDBManager object
			@parameters:
			@returns:
	*/
	public void close(){
		//Close the connection
		myDBConn.closeConnection();
	}

}