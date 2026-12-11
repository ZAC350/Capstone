package ut.JAR.VRChemistry.API;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.List;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import com.google.gson.Gson;
import ut.JAR.VRChemistry.MySQLCompleteConnector;

@WebServlet("/api/getQuizzesByType")
public class APIGetQuizzesByTypeServlet extends HttpServlet {

    class QuizItem {
        String quizId;
        String title;
    }

    class QuizListResponse {
        boolean success;
        QuizItem[] quizzes;
    }

    @Override
    protected void doGet(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        
        response.setContentType("application/json");
        response.setCharacterEncoding("UTF-8");
        response.setHeader("Access-Control-Allow-Origin", "*");

        PrintWriter out = response.getWriter();
        Gson gson = new Gson();
        String kind = request.getParameter("kind");

        try {
            MySQLCompleteConnector connector = new MySQLCompleteConnector();
            connector.doConnection();
            Connection conn = connector.getConnection();

            // Buscamos los quizzes de este tipo que tengan un ownerId (creados por profesores)
            String sql = "SELECT quizId, title FROM quiz WHERE kind = ? AND ownerId IS NOT NULL";
            PreparedStatement pstmt = conn.prepareStatement(sql);
            pstmt.setString(1, kind);
            ResultSet rs = pstmt.executeQuery();

            List<QuizItem> list = new ArrayList<>();
            while (rs.next()) {
                QuizItem item = new QuizItem();
                item.quizId = rs.getString("quizId");
                item.title = rs.getString("title");
                list.add(item);
            }

            QuizListResponse res = new QuizListResponse();
            res.success = true;
            res.quizzes = list.toArray(new QuizItem[0]);

            out.print(gson.toJson(res));
            
            rs.close();
            pstmt.close();
            connector.closeConnection();

        } catch (Exception e) {
            e.printStackTrace();
            out.print("{\"success\": false, \"message\": \"Error: " + e.getMessage() + "\"}");
        }
    }
}