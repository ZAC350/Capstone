package ut.JAR.VRChemistry.API;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.PreparedStatement;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import com.google.gson.Gson;
import ut.JAR.VRChemistry.MySQLCompleteConnector;

@WebServlet("/api/updateQuizConfig")
public class APIUpdateQuizConfigServlet extends HttpServlet {

    class UpdateRequest {
        String quizId;
        String tableScope;
        String categories;
        String symbols;
        String activityIds;
        int questionCount;
    }

    class UpdateResponse {
        boolean success;
        String message;
    }

    @Override
    protected void doPost(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        
        response.setContentType("application/json");
        response.setCharacterEncoding("UTF-8");
        response.setHeader("Access-Control-Allow-Origin", "*");

        PrintWriter out = response.getWriter();
        Gson gson = new Gson();

        try {
            UpdateRequest req = gson.fromJson(request.getReader(), UpdateRequest.class);
            UpdateResponse res = new UpdateResponse();

            if (req.quizId == null) {
                res.success = false;
                res.message = "Falta el ID del quiz.";
                out.print(gson.toJson(res));
                return;
            }

            MySQLCompleteConnector connector = new MySQLCompleteConnector();
            connector.doConnection();
            Connection conn = connector.getConnection();

            if (conn != null) {
                String sql = "UPDATE quiz SET tableScope=?, categories=?, symbols=?, activityIds=?, questionCount=? WHERE quizId=?";
                PreparedStatement pstmt = conn.prepareStatement(sql);
                pstmt.setString(1, req.tableScope);
                pstmt.setString(2, req.categories);
                pstmt.setString(3, req.symbols);
                pstmt.setString(4, req.activityIds);
                pstmt.setInt(5, req.questionCount);
                pstmt.setString(6, req.quizId);

                int rows = pstmt.executeUpdate();
                if (rows > 0) {
                    res.success = true;
                    res.message = "Configuración actualizada correctamente.";
                } else {
                    res.success = false;
                    res.message = "No se encontró el quiz para actualizar.";
                }
                pstmt.close();
            } else {
                res.success = false;
                res.message = "Error de conexión.";
            }
            
            out.print(gson.toJson(res));
            connector.closeConnection();

        } catch (Exception e) {
            e.printStackTrace();
            response.setStatus(HttpServletResponse.SC_INTERNAL_SERVER_ERROR);
            out.print("{\"success\": false, \"message\": \"Error: " + e.getMessage() + "\"}");
        }
    }
}