import React,{useState} from "react";


const FormContact = (props) => {
    const [contactName,setContactName]=useState("");
    const [contactEmail,setContactEmail]=useState("");

    const submit = () =>{
        if(contactEmail.length >0 && contactName.length >0){
        props.addContact(contactName,contactEmail);
        setContactName("");
        setContactEmail("");
        }
        
    }

    return(
        <div>
            <div className="mb-3">
                <form>
                    <div className="mb-3">
                        <label className="form-label">Введите имя:</label>
                        <input className="form-control" type="text"
                        value={contactName}
                        onChange={(e)=>{setContactName(e.target.value)}}
                        ></input>
                    </div>
                </form>
                <form>
                    <div className="mb-3">
                        <label className="form-label">Введите email:</label>
                        <input className="form-control" type="text"
                        value={contactEmail}
                        onChange={(e)=>{setContactEmail(e.target.value)}}
                        ></input>
                    </div>
                </form>
            </div>
                <div>
                    <button
                    className='btn btn-primary'
                    onClick={()=>{submit()}}
                    >
                      Добавить Контакт
                    </button>
                </div>
        </div>
    )
}
export default FormContact;