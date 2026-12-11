<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> VR Chemistry Lab - Validating... </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head> 
	
	<body>
		<div class="form-card">
	<%
		String userName = request.getParameter("userName");
		String userPass = request.getParameter("userPass");
		
		try{
			applicationDBAuthenticationGoodComplete appDBAuth = new applicationDBAuthenticationGoodComplete();
			ResultSet res=appDBAuth.authenticate(userName, userPass);
		
			if (res.next()){
				session.setAttribute("currentPage", "VRC_Validation.jsp");
				session.setAttribute("userName", userName);
				response.sendRedirect("VRC_Menuelement.jsp");
			} else{
				session.setAttribute("userName", null);
				response.sendRedirect("VRC_Login.html");
			}
			res.close();
			appDBAuth.close();
		} catch(Exception e){
			e.printStackTrace();
			out.println("<div class='alert alert-error'><h3>Authentication Error</h3><p>" + e.getMessage() + "</p><a href='VRC_Login.html'>Try again</a></div>");
		}
	%>
		</div>
	</body>
</html>