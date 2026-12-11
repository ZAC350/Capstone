<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Admin - Manage All Students </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_AdminAddStudents.jsp" class="btn-nav">Add New Student</a>
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> All Students </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AdminStudents.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AdminStudents.jsp");
						
						String deleteId = request.getParameter("deleteId");
						if(deleteId != null && !deleteId.isEmpty()){
							boolean deleted = appDBauth.removeStudent(deleteId);
							if(deleted){ out.println("<div class='alert alert-success'>Student " + deleteId + " deleted successfully.</div>"); }
							else{ out.println("<div class='alert alert-error'>Error deleting student. They might have grades linked.</div>"); }
						}
						
						ResultSet studentRes = appDBauth.selectAllStudentsForAdmin();
			%>
						<div class="table-responsive">
							<table>
								<tr>
									<th>Student ID</th>
									<th>Student Name</th>
									<th>Assigned Teacher</th>
									<th>Actions</th>
								</tr>
			<%
						boolean hasStudents = false;
						while(studentRes.next()){
							hasStudents = true;
							String sId = studentRes.getString(1);
							String sName = studentRes.getString(2);
							String teacherName = studentRes.getString(3);
			%>
								<tr>
									<td><%=sId%></td>
									<td><%=sName%></td>
									<td><%=teacherName%></td>
									<td style="white-space: nowrap;">
										<form method="post" action="VRC_AdminModifyStudent.jsp" style="display:inline;"><input type="hidden" name="editId" value="<%=sId%>"/><input type="submit" class="btn-action" value="Edit"/></form>
										<form method="post" action="VRC_AdminGrades.jsp" style="display:inline;"><input type="hidden" name="studentGrade" value="<%=sId%>"/><input type="submit" class="btn-action" value="Grades"/></form>
										<form method="post" action="VRC_AdminStudents.jsp" style="display:inline;"><input type="hidden" name="deleteId" value="<%=sId%>"/><input type="submit" class="btn-action" value="Delete" onclick="return confirm('Delete student <%=sName%>?');"/></form>
									</td>
								</tr>
			<%
						}
						if(!hasStudents){ out.println("<tr><td colspan='4' style='text-align:center;'>No students found in the system.</td></tr>"); }
						studentRes.close();
			%>
							</table>
						</div>
			<%
					}else{ session.setAttribute("userName", null); response.sendRedirect("VRC_Login.html"); }
					res.close(); appDBauth.close();
				}catch(Exception e){ e.printStackTrace(); out.println("<div class='alert alert-error'>Database Error: " + e.getMessage() + "</div>"); }
			}
			%>
		</div>
	</body>
</html>