import { useEffect, useState } from "react";
import { Drawer, Box, Typography, Button, Divider } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { getPhonesByContact, getPhoneTypes } from "../api/axios";
import { formatPhone, getPhoneTypeLabelByName } from "../utils/phoneUtils";
import PhoneIcon from "@mui/icons-material/Phone";

function ContactDrawer({ open, onClose, contact }) {
    const [phones, setPhones] = useState([]);
    const [types, setTypes] = useState([]);
    const role = localStorage.getItem("role");
    const navigate = useNavigate();

    const getPhoneTypeLabelById = (phoneTypeId) => {
        const found = types.find((t) => t.id === phoneTypeId);
        if (!found) return "";
        return getPhoneTypeLabelByName(found.name);
    };

    useEffect(() => {
        getPhoneTypes().then((res) => setTypes(res.data));
    }, []);

    useEffect(() => {
        if (contact) {
            getPhonesByContact(contact.id).then((res) => setPhones(res.data));
        } else {
            setPhones([]);
        }
    }, [contact]);

    return (
        <Drawer anchor="bottom" open={open} onClose={onClose}>
            <Box className="drawer">
                <Typography variant="h5" className="drawer-title">
                    {contact?.lastName} {contact?.firstName} {contact?.middleName}
                </Typography>

                <Typography className="drawer-email">
                    {contact?.email || "Email не указан"}
                </Typography>

                <Divider sx={{ my: 2 }} />

                <Typography variant="h6" sx={{ mb: 1 }}>
                    Телефоны
                </Typography>

                <div className="contact-details">
                    {phones.length > 0 ? (
                        phones.map((p) => (
                            <div key={p.id} className="phone-item">
                                <div className="phone-type">
                                    {getPhoneTypeLabelById(p.phoneTypeId)}
                                </div>

                                <div className="phone-number">
                                    <PhoneIcon sx={{ fontSize: 16, mr: 1 }} />
                                    {formatPhone(p.number)}
                                </div>
                            </div>
                        ))
                    ) : (
                        <Typography className="empty-text">
                            Телефоны не указаны
                        </Typography>
                    )}
                </div>

                <div className="form-buttons">
                    <Button variant="outlined" onClick={onClose}>
                        Закрыть
                    </Button>

                    {role === "ADMIN" && contact && (
                        <Button
                            variant="contained"
                            onClick={() => navigate(`/contact/edit/${contact.id}`)}
                        >
                            Редактировать
                        </Button>
                    )}
                </div>
            </Box>
        </Drawer>
    );
}

export default ContactDrawer;