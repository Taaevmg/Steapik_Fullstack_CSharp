import React from "react";
import RowTableContact from "./components/RowTableContact";



const TableContact = (props) =>
{
    return (
        <div>
            <table className="table table-hover">
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Имя Контакта</th>
                        <th>Email</th>
                    </tr>
                </thead>
                <tbody>
            {
            props.contacts.map(
                contacts => 
                    <RowTableContact
                    key={contacts.id}
                    id={contacts.id}
                    name={contacts.name}
                    email={contacts.email}
                    deleteContact={props.deleteContact}
                    />
            )               
            }
                </tbody>
            </table>

        </div>
    )
}

export default TableContact;