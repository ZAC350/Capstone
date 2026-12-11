<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>
<%@ page contentType="text/html; charset=UTF-8" pageEncoding="UTF-8" %>

<%!
	// Escala de notas: A 90-100, B 80-89, C 70-79, D 60-69, F < 60
	static String letterGrade(double percent) {
		if (percent >= 90) return "A";
		if (percent >= 80) return "B";
		if (percent >= 70) return "C";
		if (percent >= 60) return "D";
		return "F";
	}
%>

<html>
	<head>
		<title> Student Grades </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
	</head>
	
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_Studentlist.jsp" class="btn-nav">Back to Student List</a>
			</div>
			
			<h1> Grades </h1>
			
			<%
			String studentId = request.getParameter("studentGrade");
			
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				session.setAttribute("currentPage", null);
				session.setAttribute("userName",null);
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_Grades.jsp"; 
				String userName= session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res=appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_Grades.jsp");
						
						if(studentId != null && !studentId.isEmpty()){
			%>
							<h3 style="text-align: left;">Grades for student: <strong><%= studentId %></strong></h3>
							<div class="table-responsive">
								<table>
									<tr>
										<th>Quiz / Exam</th>
										<th>Score</th>
										<th>Percentage</th>
										<th>Letter</th>
										<th>Attempt Date</th>
									</tr>
			<%
							MySQLCompleteConnector conn = new MySQLCompleteConnector();
							conn.doConnection();
							String sql = "SELECT q.title, qa.score, qa.maxScore, qa.attemptDate " +
										 "FROM quizAttempt qa JOIN quiz q ON qa.quizId = q.quizId " +
										 "WHERE qa.studentId = ? ORDER BY qa.attemptDate DESC";
							java.sql.PreparedStatement pstmt = conn.getConnection().prepareStatement(sql);
							pstmt.setString(1, studentId);
							ResultSet grades = pstmt.executeQuery();
							boolean hasGrades = false;
							while(grades.next()){
								hasGrades = true;
								int score = grades.getInt("score");
								int maxScore = grades.getInt("maxScore");
								double percent = (maxScore > 0) ? (score * 100.0 / maxScore) : 0;
			%>
									<tr>
										<td><%=grades.getString("title")%></td>
										<td><%=score%> / <%=maxScore%></td>
										<td><%=String.format("%.1f", percent)%>%</td>
										<td><strong><%=letterGrade(percent)%></strong></td>
										<td><%=grades.getString("attemptDate")%></td>
									</tr>
			<%
							}
							if(!hasGrades){
								out.println("<tr><td colspan='5' style='text-align:center;'>This student has no grades registered yet.</td></tr>");
							}
							grades.close();
							pstmt.close();
							conn.closeConnection();
						} else {
							out.println("<div class='alert alert-error'>Error: No student was selected.</div>");
						}
			%>
								</table>
							</div>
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