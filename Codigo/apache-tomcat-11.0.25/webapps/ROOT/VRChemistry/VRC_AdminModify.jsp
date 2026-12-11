<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Admin - Modify User </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Modify User </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AdminModify.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AdminModify.jsp");
						
						String editId = request.getParameter("editId");
						String action = request.getParameter("action");
						
						if(action != null && editId != null){
							if(action.equals("updateData")){
								String newName = request.getParameter("newName");
								String newEmail = request.getParameter("newEmail");
								boolean nameUpdated = appDBauth.modifyUser(editId, "name", newName);
								boolean emailUpdated = appDBauth.modifyUser(editId, "email", newEmail);
								if(nameUpdated && emailUpdated){ out.println("<div class='alert alert-success'>User data updated successfully!</div>"); }
								else{ out.println("<div class='alert alert-error'>Error updating user data.</div>"); }
							}else if(action.equals("updateRole")){
								String newRole = request.getParameter("newRole");
								boolean roleUpdated = appDBauth.modifyRole(editId, "roleId", newRole);
								if(roleUpdated){ out.println("<div class='alert alert-success'>User role updated successfully!</div>"); }
								else{ out.println("<div class='alert alert-error'>Error updating role.</div>"); }
							}
						}
						
						if(editId != null && !editId.isEmpty()){
							ResultSet fullData = appDBauth.selectUserFull(editId);
							if(fullData.next()){
								String currentName = fullData.getString(2);
								String currentEmail = fullData.getString(3);
								String currentRole = fullData.getString(4);
								if(currentRole == null) currentRole = "";
			%>
								<h3 style="text-align: left;">Editing User: <strong><%=editId%></strong></h3>
								
								<h4>1. Modify Personal Data</h4>
								<form method="post" action="VRC_AdminModify.jsp">
									<input type="hidden" name="action" value="updateData"/>
									<input type="hidden" name="editId" value="<%=editId%>"/>
									<div class="input-group">
										<label>Full Name:</label>
										<input type="text" name="newName" value="<%=currentName%>" required/>
									</div>
									<div class="input-group">
										<label>Email:</label>
										<input type="email" name="newEmail" value="<%=currentEmail%>" required/>
									</div>
									<button type="submit" class="btn-submit">Save Data</button>
								</form>
								
								<hr style="margin: 30px 0; border: 0; border-top: 1px solid #eaeaea;">
								
								<h4>2. Modify Role</h4>
								<form method="post" action="VRC_AdminModify.jsp">
									<input type="hidden" name="action" value="updateRole"/>
									<input type="hidden" name="editId" value="<%=editId%>"/>
									<div class="input-group">
										<label>Select Role:</label>
										<select name="newRole">
											<option value="rol1" <%= currentRole.equals("rol1") ? "selected" : "" %>>Teacher</option>
											<option value="rol2" <%= currentRole.equals("rol2") ? "selected" : "" %>>Administrator</option>
										</select>
									</div>
									<button type="submit" class="btn-submit">Save Role</button>
								</form>
								
								<div style="text-align: center; margin-top: 20px;">
									<button class="btn-cancel" onclick="location.href='VRC_AdminModify.jsp'" style="width:auto;">Cancel</button>
								</div>
			<%
							}else{ out.println("<div class='alert alert-error'>User not found.</div>"); }
							fullData.close();
						}else{
							ResultSet usersRes = appDBauth.selectUser(userName);
			%>
							<div class="table-responsive">
								<table>
									<tr><th>Username</th><th>Full Name</th><th>Action</th></tr>
			<%
							boolean hasUsers = false;
							while(usersRes.next()){
								hasUsers = true;
								String uId = usersRes.getString(1);
								String uName = usersRes.getString(2);
			%>
								<tr>
									<td><%=uId%></td>
									<td><%=uName%></td>
									<td>
										<form method="post" action="VRC_AdminModify.jsp" style="display:inline;">
											<input type="hidden" name="editId" value="<%=uId%>"/>
											<input type="submit" class="btn-action" value="Edit"/>
										</form>
									</td>
								</tr>
			<%
							}
							if(!hasUsers){ out.println("<tr><td colspan='3' style='text-align:center;'>No other users found.</td></tr>"); }
							usersRes.close();
			%>
								</table>
							</div>
			<%
						}
					}else{ session.setAttribute("userName", null); response.sendRedirect("VRC_Login.html"); }
					res.close(); appDBauth.close();
				}catch(Exception e){ e.printStackTrace(); out.println("<div class='alert alert-error'>Database Error: " + e.getMessage() + "</div>"); }
			}
			%>
		</div>
	</body>
</html>