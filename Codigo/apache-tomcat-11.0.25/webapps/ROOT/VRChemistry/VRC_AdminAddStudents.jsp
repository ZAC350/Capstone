<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Admin - Add Student </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="form-card">
			<div class="top-nav">
				<a href="VRC_AdminStudents.jsp" class="btn-nav">Back to Student List</a>
			</div>
			
			<h1> Add New Student </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AdminAddStudents.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AdminAddStudents.jsp");
						
						String action = request.getParameter("action");
						if(action != null && action.equals("add")){
							String newId = request.getParameter("studentId");
							String newName = request.getParameter("studentName");
							String teacherId = request.getParameter("teacherId");
							boolean added = appDBauth.studentAdd(newId, newName, teacherId);
							if(added){ out.println("<div class='alert alert-success'>Student added successfully!</div>"); }
							else{ out.println("<div class='alert alert-error'>Error adding student. ID might exist.</div>"); }
						}
						
						ResultSet teachersRes = appDBauth.selectAllTeachers();
			%>
						<form method="post" action="VRC_AdminAddStudents.jsp">
							<input type="hidden" name="action" value="add"/>
							
							<div class="input-group">
								<label>Student ID (e.g., S200):</label>
								<input type="text" name="studentId" required/>
							</div>
							
							<div class="input-group">
								<label>Student Full Name:</label>
								<input type="text" name="studentName" required/>
							</div>
							
							<div class="input-group">
								<label>Assign to Teacher:</label>
								<select name="teacherId" required>
									<option value="">-- Select a Teacher --</option>
									<% while(teachersRes.next()){ String tId = teachersRes.getString(1); String tName = teachersRes.getString(2); %>
										<option value="<%=tId%>"><%=tName%> (<%=tId%>)</option>
									<% } teachersRes.close(); %>
								</select>
							</div>
							
							<button type="submit" class="btn-submit">Add Student</button>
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