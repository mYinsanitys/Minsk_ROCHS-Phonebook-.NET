import { useState } from "react";
import { useForm } from "react-hook-form";
import {
    Alert,
    Box,
    Button,
    Container,
    Link,
    Paper,
    TextField,
    Typography,
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import api from "../api/axios";

function RegisterPage() {
    const navigate = useNavigate();
    const [serverMessage, setServerMessage] = useState("");
    const [serverError, setServerError] = useState("");

    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm();

    const onSubmit = async (data) => {
        try {
            setServerError("");
            setServerMessage("");

            await api.post("/auth/register", {
                username: data.username,
                email: data.email,
                password: data.password,
            });

            setServerMessage("Регистрация прошла успешно. Теперь можно войти.");
        } catch (error) {
            console.error("REGISTER ERROR FULL:", error);
            console.error("REGISTER ERROR RESPONSE:", error.response);
            console.error("REGISTER ERROR DATA:", error.response?.data);

            const message =
                error.response?.data?.message ||
                error.response?.data?.error ||
                "Ошибка регистрации";

            setServerError(message);
        }
    };

    return (
        <Container maxWidth="sm" sx={{ mt: 10 }}>
            <Paper elevation={3} sx={{ p: 4 }}>
                <Typography variant="h4" mb={3} textAlign="center">
                    Регистрация
                </Typography>

                {serverMessage && (
                    <Alert severity="success" sx={{ mb: 2 }}>
                        {serverMessage}
                    </Alert>
                )}

                {serverError && (
                    <Alert severity="error" sx={{ mb: 2 }}>
                        {serverError}
                    </Alert>
                )}

                <Box component="form" onSubmit={handleSubmit(onSubmit)}>
                    <TextField
                        label="Username"
                        fullWidth
                        margin="normal"
                        {...register("username", { required: "Введите username" })}
                        error={!!errors.username}
                        helperText={errors.username?.message}
                    />

                    <TextField
                        label="Email"
                        fullWidth
                        margin="normal"
                        {...register("email", { required: "Введите email" })}
                        error={!!errors.email}
                        helperText={errors.email?.message}
                    />

                    <TextField
                        label="Пароль"
                        type="password"
                        fullWidth
                        margin="normal"
                        {...register("password", { required: "Введите пароль" })}
                        error={!!errors.password}
                        helperText={errors.password?.message}
                    />

                    <Button
                        type="submit"
                        variant="contained"
                        fullWidth
                        sx={{ mt: 3 }}
                        disabled={isSubmitting}
                    >
                        Зарегистрироваться
                    </Button>

                    <Typography sx={{ mt: 2, textAlign: "center" }}>
                        Уже есть аккаунт?{" "}
                        <Link component="button" onClick={() => navigate("/login")}>
                            Войти
                        </Link>
                    </Typography>
                </Box>
            </Paper>
        </Container>
    );
}

export default RegisterPage;