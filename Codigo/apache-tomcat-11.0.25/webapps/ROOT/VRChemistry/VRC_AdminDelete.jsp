<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Admin - Delete User </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Delete User </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AdminDelete.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AdminDelete.jsp");
						
						String deleteUser = request.getParameter("deleteUser");
						if(deleteUser != null && !deleteUser.isEmpty()){
							boolean deleted = appDBauth.removeUser(deleteUser);
							if(deleted){ out.println("<div class='alert alert-success'>User '" + deleteUser + "' deleted successfully.</div>"); }
							else{ out.println("<div class='alert alert-error'>Error deleting user.</div>"); }
						}
						
						ResultSet usersRes = appDBauth.selectUser(userName);
			%>
						<div class="table-responsive">
							<table>
								<tr>
									<th>Username</th>
									<th>Full Name</th>
									<th>Action</th>
								</tr>
			<%
						boolean hasUsers = false;
						while(usersRes.next()){
							hasUsers = true;
							String uName = usersRes.getString(1);
							String uFullName = usersRes.getString(2);
			%>
								<tr>
									<td><%=uName%></td>
									<td><%=uFullName%></td>
									<td>
										<form method="post" action="VRC_AdminDelete.jsp" style="display:inline;">
											<input type="hidden" name="deleteUser" value="<%=uName%>"/>
											<input type="submit" class="btn-action" value="Delete" onclick="return confirm('Are you sure you want to delete the user <%=uName%>?');"/>
										</form>
									</td>
								</tr>
			<%
						}
						if(!hasUsers){ out.println("<tr><td colspan='3' style='text-align:center;'>No other users found in the system.</td></tr>"); }
						usersRes.close();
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