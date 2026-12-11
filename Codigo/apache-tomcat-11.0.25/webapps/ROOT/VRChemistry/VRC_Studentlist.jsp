<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> VR Chemistry Lab - Student List</title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Student List </h1>
			
			<% 
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_Studentlist.jsp";
				String userName= session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_Studentlist.jsp");
						
						ResultSet studentRes = appDBauth.selectStudentList(userName);
						boolean hasstudents = false;
			%>
						<div class="table-responsive">
							<table>
								<tr>
									<th>Student ID</th>
									<th>Student Name</th>
									<th>Action</th>
								</tr>
			<%
						while(studentRes.next()){
							hasstudents = true;
							String currentStudentId = studentRes.getString(1);
							String currentStudentName = studentRes.getString(2);
			%>
								<tr>
									<td><%=currentStudentId%></td>
									<td><%=currentStudentName%></td>
									<td>
										<form method="post" action="VRC_Grades.jsp" style="display:inline;">
											<input type="hidden" name="studentGrade" value="<%=currentStudentId%>"/>
											<input type="submit" class="btn-action" value="Grades"/>
										</form>
									</td>
								</tr>
			<%	
						}
						if(!hasstudents){
							out.println("<tr><td colspan='3' style='text-align:center;'>No students found.</td></tr>");
						}
						studentRes.close();
			%>
							</table>
						</div>
			<%
					}else{
						session.setAttribute("userName",null);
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