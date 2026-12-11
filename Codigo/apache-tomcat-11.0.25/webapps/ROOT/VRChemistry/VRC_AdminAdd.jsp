<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Admin - Add New User </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="form-card">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Add New User </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AdminAdd.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AdminAdd.jsp");
						
						String action = request.getParameter("action");
						if(action != null && action.equals("addUser")){
							String newUser = request.getParameter("newUser");
							String newPass = request.getParameter("newPass");
							String newName = request.getParameter("newName");
							String newEmail = request.getParameter("newEmail");
							String newRole = request.getParameter("newRole");
							
							boolean added = appDBauth.adminAddUser(newUser, newName, newPass, newEmail, newRole);
							
							if(added){
								out.println("<div class='alert alert-success'>User '" + newUser + "' created successfully!</div>");
							}else{
								out.println("<div class='alert alert-error'>Error creating user. Username might already exist.</div>");
							}
						}
			%>
						<form method="post" action="VRC_AdminAdd.jsp">
							<input type="hidden" name="action" value="addUser"/>
							<div class="input-group">
								<label>Username:</label>
								<input type="text" name="newUser" required/>
							</div>
							<div class="input-group">
								<label>Password:</label>
								<input type="password" name="newPass" required/>
							</div>
							<div class="input-group">
								<label>Full Name:</label>
								<input type="text" name="newName" required/>
							</div>
							<div class="input-group">
								<label>Email:</label>
								<input type="email" name="newEmail" required/>
							</div>
							<div class="input-group">
								<label>Role:</label>
								<select name="newRole">
									<option value="rol1">Teacher</option>
									<option value="rol2">Administrator</option>
								</select>
							</div>
							<button type="submit" class="btn-submit">Create User</button>
						</form>
			<%
					}else{ session.setAttribute("userName", null); response.sendRedirect("VRC_Login.html"); }
					res.close(); appDBauth.close();
				}catch(Exception e){ e.printStackTrace(); out.println("<div class='alert alert-error'>Database Error: " + e.getMessage() + "</div>"); }
			}
			%>
		</div>
	</body>
</html>