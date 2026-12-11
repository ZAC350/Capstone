<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> Modify Student </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Modify Student </h1>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_ModifyStudent.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_ModifyStudent.jsp");
						
						String editId = request.getParameter("editId");
						String action = request.getParameter("action");
						
						if(action != null && action.equals("update") && editId != null){
							String newName = request.getParameter("newStudentName");
							boolean updated = appDBauth.modifyStudent(editId, newName);
							
							if(updated){
								out.println("<div class='alert alert-success'>Student " + editId + " updated successfully!</div>");
							}else{
								out.println("<div class='alert alert-error'>Error updating student.</div>");
							}
							editId = null; 
						}
						
						if(editId != null && !editId.isEmpty()){
							ResultSet studentData = appDBauth.selectStudent(editId);
							if(studentData.next()){
								String currentName = studentData.getString(2);
			%>
								<h3 style="text-align: left;">Editing Student ID: <strong><%=editId%></strong></h3>
								<div class="form-card" style="max-width:100%; box-shadow:none; border:none; padding:0;">
									<form method="post" action="VRC_ModifyStudent.jsp">
										<input type="hidden" name="action" value="update"/>
										<input type="hidden" name="editId" value="<%=editId%>"/>
										
										<div class="input-group">
											<label>New Student Name:</label>
											<input type="text" name="newStudentName" value="<%=currentName%>" required/>
										</div>
										
										<button type="submit" class="btn-submit">Save Changes</button>
										<button type="button" class="btn-cancel" onclick="location.href='VRC_ModifyStudent.jsp'">Cancel</button>
									</form>
								</div>
			<%
							}else{
								out.println("<div class='alert alert-error'>Student not found.</div>");
							}
							studentData.close();
						}else{
							ResultSet studentRes = appDBauth.selectStudentList(userName);
			%>
							<div class="table-responsive">
								<table>
									<tr>
										<th>Student ID</th>
										<th>Student Name</th>
										<th>Action</th>
									</tr>
			<%
							boolean hasStudents = false;
							while(studentRes.next()){
								hasStudents = true;
								String sId = studentRes.getString(1);
								String sName = studentRes.getString(2);
			%>
								<tr>
									<td><%=sId%></td>
									<td><%=sName%></td>
									<td>
										<form method="post" action="VRC_ModifyStudent.jsp" style="display:inline;">
											<input type="hidden" name="editId" value="<%=sId%>"/>
											<input type="submit" class="btn-action" value="Edit"/>
										</form>
									</td>
								</tr>
			<%
							}
							if(!hasStudents){
								out.println("<tr><td colspan='3' style='text-align:center;'>No students found.</td></tr>");
							}
							studentRes.close();
			%>
								</table>
							</div>
			<%
						}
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