<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Add Student </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="form-card">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Add New Student </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AddStudent.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AddStudent.jsp");
						
						String action = request.getParameter("action");
						if(action != null && action.equals("add")){
							String newStudentId = request.getParameter("studentId");
							String newStudentName = request.getParameter("studentName");
							boolean success = appDBauth.studentAdd(newStudentId, newStudentName, userName);
							
							if(success){
								out.println("<div class='alert alert-success'>Student added successfully!</div>");
							}else{
								out.println("<div class='alert alert-error'>Error adding student. ID might already exist.</div>");
							}
						}
			%>
						<form method="post" action="VRC_AddStudent.jsp">
							<input type="hidden" name="action" value="add"/>
							
							<div class="input-group">
								<label>Student ID (e.g., S103):</label>
								<input type="text" name="studentId" required/>
							</div>
							
							<div class="input-group">
								<label>Student Full Name:</label>
								<input type="text" name="studentName" required/>
							</div>
							
							<button type="submit" class="btn-submit">Add Student</button>
						</form>
			<%
					}else{
						session.setAttribute("userName", null);
						response.sendRedirect("VRC_Login.html");
					}
					res.close();
					appDBauth.close();
				}catch(Exception e){
					e.printStackTrace();
					out.println("<div class='alert alert-error'>Database Error: " + e.getMessage() + "</div>");
				}
			}
			%>
		</div>
	</body>
</html>