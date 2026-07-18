import React from "react";
import './TopTable.css';

class test {
    test(id,name){
this.id = id;
this.name = name;
}
};
const test1 = new test(1,"name");
let id = 1;
let name = "name";
const TopTable = ({id,name}) => {

    return (
        <div className="container mt-5">
            <div className="card">
            <div className="card-header">
                <div className="card-body">
                    <table className="table table-hover">

                    <tr>
                        <th>1 {id}</th>
                        <th>2 {name}</th>
                    </tr>

                    </table>  
                </div>
            </div>
            </div>
        </div>
    );

}
export default TopTable;