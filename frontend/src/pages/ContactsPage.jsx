import { useEffect, useState } from "react";
import {
    Container,
    Typography,
    TextField,
    Button,
    Paper,
    List,
    ListItem,
    ListItemText,
    Box
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import Layout from "../components/Layout";
import ContactDrawer from "../components/ContactDrawer";
import { getContacts, deleteContact } from "../api/axios";
import "../App.css"

function ContactsPage() {
    const [contacts, setContacts] = useState([]);
    const [search, setSearch] = useState("");
    const [selected, setSelected] = useState(null);
    const [open, setOpen] = useState(false);

    const role = localStorage.getItem("role");
    const navigate = useNavigate();

    const load = async () => {
        const res = await getContacts();
        setContacts(res.data);
    };

    const handleDelete = async (id) => {
        const confirmed = window.confirm("Удалить этот контакт?");
        if (!confirmed) return;

        await deleteContact(id);
        await load();
    };

    useEffect(() => {
        load();
    }, []);

    const filtered = contacts.filter((c) =>
        `${c.firstName || ""} ${c.middleName || ""} ${c.lastName || ""}`
            .toLowerCase()
            .includes(search.toLowerCase())
    );

    return (
        <Layout>
            <Container className="page-container">
                <Typography className="title">Контакты</Typography>

                <div className="search-bar">
                    <TextField
                        fullWidth
                        placeholder="Поиск по имени и фамилии"
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                    />

                    {role === "ADMIN" && (
                        <Button variant="contained" onClick={() => navigate("/contact/new")}>
                            +
                        </Button>
                    )}
                </div>

                <Paper className="contact-list">
                    <List>
                        {filtered.map((c) => (
                            <ListItem
                                key={c.id}
                                className="contact-item"
                                onClick={() => {
                                    setSelected(c);
                                    setOpen(true);
                                }}
                                secondaryAction={
                                    role === "ADMIN" && (
                                        <Box className="contact-actions">
                                            <Button
                                                onClick={(e) => {
                                                    e.stopPropagation();
                                                    navigate(`/contact/edit/${c.id}`);
                                                }}
                                            >
                                                Изм
                                            </Button>

                                            <Button
                                                color="error"
                                                onClick={(e) => {
                                                    e.stopPropagation();
                                                    handleDelete(c.id);
                                                }}
                                            >
                                                Удалить
                                            </Button>
                                        </Box>
                                    )
                                }
                            >
                                <ListItemText primary={`${c.lastName} ${c.firstName} ${c.middleName}`} />
                            </ListItem>
                        ))}
                    </List>
                </Paper>
            </Container>

            <ContactDrawer
                open={open}
                onClose={() => setOpen(false)}
                contact={selected}
            />
        </Layout>
    );
}

export default ContactsPage;