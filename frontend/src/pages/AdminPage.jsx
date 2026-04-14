import { Alert, Container, Paper, Typography } from "@mui/material";
import AppHeader from "../components/AppHeader";

function AdminPage() {
    return (
        <>
            <AppHeader />

            <Container maxWidth="md" sx={{ mt: 4 }}>
                <Typography variant="h4" mb={3}>
                    Панель администратора
                </Typography>

                <Alert severity="info" sx={{ mb: 2 }}>
                    Эта страничка просто есть как демонстрация страниц, разбитых по ролям.
                </Alert>

                <Paper elevation={2} sx={{ p: 3 }}>
                    <Typography>
                        Изначально я думал внести сюда административную панель, но потом принял решение добавить админ. функциональность сразу на главную страницу.
                    </Typography>
                </Paper>
            </Container>
        </>
    );
}

export default AdminPage;